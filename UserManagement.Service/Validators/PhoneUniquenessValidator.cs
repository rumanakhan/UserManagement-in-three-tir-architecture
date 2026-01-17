using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Validators;

public class PhoneUniquenessValidator : IValidator<IUserValidationData>
{
    private readonly IUserRepository _userRepository;

    public PhoneUniquenessValidator(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task ValidateAsync(IUserValidationData value)
    {
        if (string.IsNullOrEmpty(value.PhoneNumber)) return;

        var normalizedPhone = NormalizePhone(value.PhoneNumber);
        var existingUser = await _userRepository.GetByPhoneAsync(normalizedPhone);

        if (existingUser != null)
        {
            // If it's the same user, it's NOT a uniqueness violation
            if (value.UserId != null && existingUser.Id == value.UserId)
                return;

            if (existingUser.IsDeleted)
                throw new Exception("Phone number associated with soft-deleted account.");
            
            throw new Exception("Phone number is already in use.");
        }
    }

    private string NormalizePhone(string phone)
    {
        var digits = Regex.Replace(phone, @"[^\d]", "");
        if (digits.Length == 11 && digits.StartsWith("01")) digits = "88" + digits;
        if (digits.Length == 13 && digits.StartsWith("8801")) return "+" + digits;
        if (phone.StartsWith("+") && digits.Length >= 10) return "+" + digits;
        
        throw new Exception("Invalid phone number format.");
    }
}
