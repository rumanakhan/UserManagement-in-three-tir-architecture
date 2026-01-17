using MongoDB.Driver;
using UserManagement.Shared.Entities;
using UserManagement.Shared.Interfaces;
using System.Threading.Tasks;

namespace UserManagement.Repository;

public class UserRepository : MongoRepository<ApplicationUser>, IUserRepository
{
    private readonly IMongoCollection<ApplicationUser> _users;

    public UserRepository(IMongoDatabase database) : base(database, "Users")
    {
        _users = database.GetCollection<ApplicationUser>("Users");
    }

    public async Task<ApplicationUser?> GetByEmailAsync(string email)
    {
        // Case-insensitive search
        var filter = Builders<ApplicationUser>.Filter.Eq(u => u.Email, email.ToLower());
        return await _users.Find(filter).FirstOrDefaultAsync();
    }

    public async Task<ApplicationUser?> GetByPhoneAsync(string phone)
    {
        var filter = Builders<ApplicationUser>.Filter.Eq(u => u.PhoneNumber, phone);
        return await _users.Find(filter).FirstOrDefaultAsync();
    }
}
