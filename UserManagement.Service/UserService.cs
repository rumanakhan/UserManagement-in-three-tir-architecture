using System;
using System.Linq;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.Entities;
using UserManagement.Shared.Interfaces;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using BC = BCrypt.Net.BCrypt;

namespace UserManagement.Service;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;

    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto)
    {
        // 1. Normalization
        var normalizedEmail = NormalizeEmail(registerDto.Email);
        var normalizedPhone = string.IsNullOrEmpty(registerDto.PhoneNumber) ? null : NormalizePhone(registerDto.PhoneNumber);

        // 2. Uniqueness & Soft-delete Check
        var existingEmail = await _userRepository.GetByEmailAsync(normalizedEmail);
        if (existingEmail != null)
        {
            if (existingEmail.IsDeleted) throw new Exception("Account exists but is soft-deleted. Please contact admin.");
            throw new Exception("Email is already in use.");
        }

        if (normalizedPhone != null)
        {
            var existingPhone = await _userRepository.GetByPhoneAsync(normalizedPhone);
            if (existingPhone != null)
            {
                if (existingPhone.IsDeleted) throw new Exception("Phone number associated with soft-deleted account.");
                throw new Exception("Phone number is already in use.");
            }
        }

        // 3. Input Validation
        ValidateNames(registerDto.FirstName, registerDto.LastName);
        if (registerDto.DateOfBirth.HasValue) ValidateAge(registerDto.DateOfBirth.Value);
        ValidatePassword(registerDto.Password, normalizedEmail, normalizedPhone, registerDto.FirstName, registerDto.LastName);

        // 4. Create Entity & Hash Password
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

    private string NormalizeEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) throw new Exception("Email is required.");
        email = email.Trim().ToLower();
        // Additional normalization like handling gmail aliases could go here
        return email;
    }

    private string NormalizePhone(string phone)
    {
        // Simple BD normalization for +8801XXXXXXXXX
        var digits = Regex.Replace(phone, @"[^\d]", "");
        if (digits.Length == 11 && digits.StartsWith("01")) digits = "88" + digits;
        if (digits.Length == 13 && digits.StartsWith("8801")) return "+" + digits;
        
        // Default E.164 check if it already starts with +
        if (phone.StartsWith("+") && digits.Length >= 10) return "+" + digits;
        
        throw new Exception("Invalid phone number format. Expected BD format or E.164.");
    }

    private void ValidateNames(string first, string last)
    {
        if (string.IsNullOrWhiteSpace(first) || first.Length < 2 || first.Length > 50) throw new Exception("First name must be 2-50 characters.");
        if (string.IsNullOrWhiteSpace(last) || last.Length < 2 || last.Length > 50) throw new Exception("Last name must be 2-50 characters.");
        
        var nameRegex = new Regex(@"^[a-zA-Z\s\-\']+$");
        if (!nameRegex.IsMatch(first)) throw new Exception("First name contains invalid characters.");
        if (!nameRegex.IsMatch(last)) throw new Exception("Last name contains invalid characters.");
    }

    private void ValidateAge(DateTime dob)
    {
        var age = DateTime.Today.Year - dob.Year;
        if (dob.Date > DateTime.Today.AddYears(-age)) age--;
        if (age < 13) throw new Exception("User must be at least 13 years old.");
    }

    private void ValidatePassword(string password, string email, string? phone, string first, string last)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 10) throw new Exception("Password must be at least 10 characters.");
        
        bool hasUpper = password.Any(char.IsUpper);
        bool hasLower = password.Any(char.IsLower);
        bool hasDigit = password.Any(char.IsDigit);
        bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            throw new Exception("Password must include uppercase, lowercase, number, and special character.");

        // Substring checks
        var emailPrefix = email.Split('@')[0];
        if (password.Contains(emailPrefix, StringComparison.OrdinalIgnoreCase)) throw new Exception("Password cannot contain email prefix.");
        
        if (!string.IsNullOrEmpty(phone))
        {
            var phoneLast6 = phone.Substring(Math.Max(0, phone.Length - 6));
            if (password.Contains(phoneLast6)) throw new Exception("Password cannot contain phone number fragments.");
        }

        // Weak password list (Mocked)
        var weakPasswords = new[] { "Password123!", "Admin123!", "Welcome123!" };
        if (weakPasswords.Contains(password)) throw new Exception("Password is in a weak-password list.");
    }
}
