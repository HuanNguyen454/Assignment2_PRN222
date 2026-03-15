using System.Collections.Generic;
using System.Threading.Tasks;
using CareBusiness.Entities;

namespace CareRepositories;

public interface IUserRepository
{
    Task<User?> GetUserByIdAsync(int id);
    Task<User?> GetUserByEmailAsync(string email);
    Task AddUserAsync(User user);
}
