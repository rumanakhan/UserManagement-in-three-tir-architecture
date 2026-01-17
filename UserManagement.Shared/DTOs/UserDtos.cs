using System;

namespace UserManagement.Shared.DTOs;

public class UserRegisterDto
{
    public string? DisplayName { get; set; }
    public string Email { get; set; } = null!;
    public string? PhoneNumber { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public DateTime? DateOfBirth { get; set; }
    public string Password { get; set; } = null!;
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
