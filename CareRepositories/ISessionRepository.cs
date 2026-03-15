using System;
using System.Threading.Tasks;
using CareBusiness.Entities;

namespace CareRepositories;

public interface ISessionRepository
{
    Task<Session?> GetSessionByIdAsync(string sessionId);
    Task CreateSessionAsync(Session session);
    Task DeleteSessionAsync(string sessionId);
    Task CleanupExpiredSessionsAsync();
}
