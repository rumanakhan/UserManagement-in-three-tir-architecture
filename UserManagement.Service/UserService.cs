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
    private readonly IEnumerable<IValidator<UserRegisterDto>> _validators;

    public UserService(IUserRepository userRepository, IEnumerable<IValidator<UserRegisterDto>> validators)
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

        // 2. Normalization for actual saving
        var normalizedEmail = registerDto.Email.Trim().ToLower();
        var normalizedPhone = string.IsNullOrEmpty(registerDto.PhoneNumber) ? null : NormalizePhone(registerDto.PhoneNumber);

        // 3. Create Entity & Hash Password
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
