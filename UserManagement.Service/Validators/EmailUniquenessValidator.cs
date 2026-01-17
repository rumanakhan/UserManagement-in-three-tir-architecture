using System;
using System.Threading.Tasks;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Validators;

public class EmailUniquenessValidator : IValidator<IUserValidationData>
{
    private readonly IUserRepository _userRepository;

    public EmailUniquenessValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ValidateAsync(IUserValidationData value)
    {
        if (string.IsNullOrWhiteSpace(value.Email)) return; // Skip if email is null (e.g. during update if it allowed null, but here we just don't run it for update)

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
