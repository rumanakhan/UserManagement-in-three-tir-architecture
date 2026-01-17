using System.Threading.Tasks;
using UserManagement.Shared.Entities;

namespace UserManagement.Shared.Interfaces;

public interface IUserRepository : IRepository<ApplicationUser>
{
    Task<ApplicationUser?> GetByEmailAsync(string email);
    Task<ApplicationUser?> GetByPhoneAsync(string phone);
}
