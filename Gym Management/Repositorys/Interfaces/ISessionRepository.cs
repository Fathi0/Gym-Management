using Gym_Management.Entites;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.Interfaces
{
    public interface ISessionRepository : IGenaricRepository<Session>
    {
        Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? Predicate = null, CancellationToken ct = default);
        Task<bool> HasTrainerConflictAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludedSessionId = null, CancellationToken ct = default);
    }
}
