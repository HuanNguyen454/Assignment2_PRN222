using System.Threading.Tasks;
using CareBusiness;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.EntityFrameworkCore;

namespace CareDataAccess;

public class UserRepository : IUserRepository
{
    private readonly HealthcareDbContext _context;

    public UserRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task AddUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
    }
}
