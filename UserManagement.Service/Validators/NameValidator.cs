using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Validators;

public class NameValidator : IValidator<IUserValidationData>
{
    public Task ValidateAsync(IUserValidationData value)
    {
        ValidateName(value.FirstName, "First name");
        ValidateName(value.LastName, "Last name");
        return Task.CompletedTask;
    }

    private void ValidateName(string? name, string label)
    {
        if (string.IsNullOrWhiteSpace(name)) 
            throw new Exception($"{label} is required.");

        if (name.Length < 2 || name.Length > 50)
            throw new Exception($"{label} must be 2-50 characters.");

        var nameRegex = new Regex(@"^[a-zA-Z\s\-\']+$");
        if (!nameRegex.IsMatch(name))
            throw new Exception($"{label} contains invalid characters.");
    }
}
