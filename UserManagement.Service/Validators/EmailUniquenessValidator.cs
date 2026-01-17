using System;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Shared.DTOs;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Validators;

public class EmailUniquenessValidator : IValidator<UserRegisterDto>
{
    private readonly IUserRepository _userRepository;

    public EmailUniquenessValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ValidateAsync(UserRegisterDto value)
    {
        if (string.IsNullOrWhiteSpace(value.Email))
            throw new Exception("Email is required.");

        var normalizedEmail = value.Email.Trim().ToLower();
        var existingUser = await _userRepository.GetByEmailAsync(normalizedEmail);

        if (existingUser != null)
        {
            if (existingUser.IsDeleted)
                throw new Exception("Account exists but is soft-deleted. Please contact admin.");
            
            throw new Exception("Email is already in use.");
        }
    }
}
