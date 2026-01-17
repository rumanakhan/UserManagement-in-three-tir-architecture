using System;
using System.Linq;
using System.Threading.Tasks;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Validators;

public class PasswordValidator : IValidator<IUserValidationData>
{
    public Task ValidateAsync(IUserValidationData value)
    {
        if (string.IsNullOrWhiteSpace(value.Password)) return Task.CompletedTask;

        var password = value.Password;
        if (password.Length < 10)
            throw new Exception("Password must be at least 10 characters.");

        bool hasUpper = password.Any(char.IsUpper);
        bool hasLower = password.Any(char.IsLower);
        bool hasDigit = password.Any(char.IsDigit);
        bool hasSpecial = password.Any(c => !char.IsLetterOrDigit(c));

        if (!hasUpper || !hasLower || !hasDigit || !hasSpecial)
            throw new Exception("Password must include uppercase, lowercase, number, and special character.");

        if (value.Email != null)
        {
            var emailPrefix = value.Email.Split('@')[0];
            if (password.Contains(emailPrefix, StringComparison.OrdinalIgnoreCase))
                throw new Exception("Password cannot contain email prefix.");
        }

        if (!string.IsNullOrEmpty(value.PhoneNumber))
        {
            var digits = new string(value.PhoneNumber.Where(char.IsDigit).ToArray());
            if (digits.Length >= 6)
            {
                var phoneLast6 = digits.Substring(digits.Length - 6);
                if (password.Contains(phoneLast6))
                    throw new Exception("Password cannot contain phone number fragments.");
            }
        }

        var weakPasswords = new[] { "Password123!", "Admin123!", "Welcome123!" };
        if (weakPasswords.Contains(password))
            throw new Exception("Password is in a weak-password list.");

        return Task.CompletedTask;
    }
}
