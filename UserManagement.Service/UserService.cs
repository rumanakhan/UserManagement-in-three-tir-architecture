using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.Entities;
using UserManagement.Shared.Interfaces;
using BC = BCrypt.Net.BCrypt;

namespace UserManagement.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IEnumerable<IValidator<IUserValidationData>> _validators;
    private readonly IEmailService _emailService;

    public UserService(
        IUserRepository userRepository, 
        IEnumerable<IValidator<IUserValidationData>> validators,
        IEmailService emailService)
    {
        _userRepository = userRepository;
        _validators = validators;
        _emailService = emailService;
    }

    public async Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto)
    {
        // 1. Run all validators
        foreach (var validator in _validators)
        {
            await validator.ValidateAsync(registerDto);
        }

        // 2. Normalization
        var normalizedEmail = registerDto.Email.Trim().ToLower();
        var normalizedPhone = string.IsNullOrEmpty(registerDto.PhoneNumber) ? null : NormalizePhone(registerDto.PhoneNumber);

        // 3. Create Entity
        var user = new ApplicationUser
        {
            DisplayName = registerDto.DisplayName ?? $"{registerDto.FirstName} {registerDto.LastName}",
            Email = normalizedEmail,
            PhoneNumber = normalizedPhone,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            DateOfBirth = registerDto.DateOfBirth,
            PasswordHash = BC.HashPassword(registerDto.Password),
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
            Role = UserRole.NormalUser,
            Status = UserStatus.Active
        };

        await _userRepository.CreateAsync(user);

        // 4. Send Welcome Email (Fail-safe)
        _ = Task.Run(async () => 
        {
            try 
            {
                await _emailService.SendWelcomeEmailAsync(user.Email, user.DisplayName ?? user.FirstName);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Background email sending failed: {ex.Message}");
            }
        });

        return MapToResponse(user);
    }

    public async Task<UserResponseDto> AdminCreateUserAsync(AdminCreateUserDto adminDto)
    {
        // 1. Run all validators
        foreach (var validator in _validators)
        {
            await validator.ValidateAsync(adminDto);
        }

        // 2. Normalization
        var normalizedEmail = adminDto.Email.Trim().ToLower();
        var normalizedPhone = string.IsNullOrEmpty(adminDto.PhoneNumber) ? null : NormalizePhone(adminDto.PhoneNumber);

        // 3. Create Entity (with admin-specified role/status)
        var user = new ApplicationUser
        {
            DisplayName = adminDto.DisplayName ?? $"{adminDto.FirstName} {adminDto.LastName}",
            Email = normalizedEmail,
            PhoneNumber = normalizedPhone,
            FirstName = adminDto.FirstName,
            LastName = adminDto.LastName,
            DateOfBirth = adminDto.DateOfBirth,
            PasswordHash = BC.HashPassword(adminDto.Password ?? "Temp123!@#"), // Default password if not provided
            CreatedAt = DateTime.UtcNow,
            IsDeleted = false,
            Role = adminDto.Role,
            Status = adminDto.Status
        };

        await _userRepository.CreateAsync(user);

        // 4. Optional: Send notification to user that account was created by Admin
        await _emailService.SendWelcomeEmailAsync(user.Email, user.DisplayName ?? user.FirstName);

        return MapToResponse(user);
    }

    public async Task<UserResponseDto> UpdateAsync(string userId, UserUpdateDto updateDto)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.IsDeleted)
            throw new Exception("User not found.");

        updateDto.UserId = userId;

        foreach (var validator in _validators)
        {
            await validator.ValidateAsync(updateDto);
        }

        user.FirstName = updateDto.FirstName;
        user.LastName = updateDto.LastName;
        user.DisplayName = updateDto.DisplayName ?? $"{updateDto.FirstName} {updateDto.LastName}";
        user.PhoneNumber = string.IsNullOrEmpty(updateDto.PhoneNumber) ? null : NormalizePhone(updateDto.PhoneNumber);
        user.DateOfBirth = updateDto.DateOfBirth;

        await _userRepository.UpdateAsync(userId, user);

        return MapToResponse(user);
    }

    public async Task<UserResponseDto> UpdateUserStatusAsync(string userId, UserStatus status)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.IsDeleted)
            throw new Exception("User not found.");

        user.Status = status;
        await _userRepository.UpdateAsync(userId, user);

        return MapToResponse(user);
    }

    public async Task<IEnumerable<UserResponseDto>> GetUsersAsync(UserRole? role = null, UserStatus? status = null)
    {
        var users = await _userRepository.GetAllAsync();
        
        var query = users.Where(u => !u.IsDeleted);
        
        if (role.HasValue) query = query.Where(u => u.Role == role.Value);
        if (status.HasValue) query = query.Where(u => u.Status == status.Value);

        return query.Select(MapToResponse);
    }

    private UserResponseDto MapToResponse(ApplicationUser user)
    {
        return new UserResponseDto
        {
            Id = user.Id!,
            DisplayName = user.DisplayName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }

    private string NormalizePhone(string phone)
    {
        var digits = Regex.Replace(phone, @"[^\d]", "");
        if (digits.Length == 11 && digits.StartsWith("01")) digits = "88" + digits;
        if (digits.Length == 13 && digits.StartsWith("8801")) return "+" + digits;
        if (phone.StartsWith("+") && digits.Length >= 10) return "+" + digits;
        return "+" + digits;
    }
}
