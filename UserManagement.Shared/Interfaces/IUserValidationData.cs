using System;

namespace UserManagement.Shared.Interfaces;

public interface IUserValidationData
{
    string? FirstName { get; }
    string? LastName { get; }
    string? Email { get; }
    string? PhoneNumber { get; }
    DateTime? DateOfBirth { get; }
    string? Password { get; }
    string? UserId { get; } // Used to exclude current user in uniqueness checks
}
