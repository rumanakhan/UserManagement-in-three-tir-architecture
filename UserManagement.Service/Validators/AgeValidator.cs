using System;
using System.Threading.Tasks;
using UserManagement.Shared.Interfaces;

namespace UserManagement.Service.Validators;

public class AgeValidator : IValidator<IUserValidationData>
{
    public Task ValidateAsync(IUserValidationData value)
    {
        if (!value.DateOfBirth.HasValue) return Task.CompletedTask;

        var dob = value.DateOfBirth.Value;
        var age = DateTime.Today.Year - dob.Year;
        if (dob.Date > DateTime.Today.AddYears(-age)) age--;

        if (age < 13)
            throw new Exception("User must be at least 13 years old.");

        return Task.CompletedTask;
    }
}
