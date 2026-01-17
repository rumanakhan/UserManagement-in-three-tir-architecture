using System;
using UserManagement.Shared.Entities;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Shared.DTOs;

public class AdminCreateUserDto : IUserValidationData
{
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? DisplayName { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public UserRole Role { get; set; } = UserRole.NormalUser;
    public UserStatus Status { get; set; } = UserStatus.Active;

    // Password might be generated or provided by admin
    public string? Password { get; set; }

    string? IUserValidationData.UserId => null;
}
