using System;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Shared.DTOs;

public class UserRegisterDto : IUserValidationData
{
    public string? DisplayName { get; set; }
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string Password { get; set; } = null!;

    string? IUserValidationData.UserId => null;
}

public class UserUpdateDto : IUserValidationData
{
    public string? DisplayName { get; set; }
    public string? PhoneNumber { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }

    // Read-only properties for validation interface compliance
    string? IUserValidationData.Email => null;
    string? IUserValidationData.Password => null;
    public string? UserId { get; set; } 
}

public class UserResponseDto
{
    public string Id { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
}
