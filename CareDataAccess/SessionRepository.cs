using System;
using System.Linq;
using System.Threading.Tasks;
using CareBusiness;
using CareBusiness.Entities;
using CareRepositories;
using Microsoft.EntityFrameworkCore;

namespace CareDataAccess;

public class SessionRepository : ISessionRepository
{
    private readonly HealthcareDbContext _context;

    public SessionRepository(HealthcareDbContext context)
    {
        _context = context;
    }

    public async Task<Session?> GetSessionByIdAsync(string sessionId)
    {
        return await _context.Sessions
            .Include(s => s.User)
            .FirstOrDefaultAsync(s => s.SessionID == sessionId);
    }

    public async Task CreateSessionAsync(Session session)
    {
        await _context.Sessions.AddAsync(session);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteSessionAsync(string sessionId)
    {
        var session = await _context.Sessions.FindAsync(sessionId);
        if (session != null)
        {
            _context.Sessions.Remove(session);
            await _context.SaveChangesAsync();
        }
    }

    public async Task CleanupExpiredSessionsAsync()
    {
        var expiredSessions = await _context.Sessions
            .Where(s => s.ExpiresAt < DateTime.UtcNow)
            .ToListAsync();

        if (expiredSessions.Count > 0)
        {
            _context.Sessions.RemoveRange(expiredSessions);
            await _context.SaveChangesAsync();
        }
    }
}
