using System.Threading.Tasks;

namespace UserManagement.Shared.Interfaces;

public interface IValidator<T>
{
    Task ValidateAsync(T value);
}
