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

    public UserService(IUserRepository userRepository, IEnumerable<IValidator<IUserValidationData>> validators)
    {
        _userRepository = userRepository;
        _validators = validators;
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
            IsDeleted = false
        };

        await _userRepository.CreateAsync(user);

        return MapToResponse(user);
    }

    public async Task<UserResponseDto> UpdateAsync(string userId, UserUpdateDto updateDto)
    {
        // 1. Fetch existing user
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null || user.IsDeleted)
            throw new Exception("User not found.");

        // 2. Set the UserId for validation context
        updateDto.UserId = userId;

        // 3. Run all applicable validators
        foreach (var validator in _validators)
        {
            await validator.ValidateAsync(updateDto);
        }

        // 4. Update fields (preserving Email, Password, IsDeleted)
        user.FirstName = updateDto.FirstName;
        user.LastName = updateDto.LastName;
        user.DisplayName = updateDto.DisplayName ?? $"{updateDto.FirstName} {updateDto.LastName}";
        user.PhoneNumber = string.IsNullOrEmpty(updateDto.PhoneNumber) ? null : NormalizePhone(updateDto.PhoneNumber);
        user.DateOfBirth = updateDto.DateOfBirth;

        await _userRepository.UpdateAsync(userId, user);

        return MapToResponse(user);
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
