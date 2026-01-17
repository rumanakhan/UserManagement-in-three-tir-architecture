using System.Threading.Tasks;

namespace UserManagement.Shared.Interfaces;

public interface IEmailService
{
    Task SendWelcomeEmailAsync(string toEmail, string userName);
}
