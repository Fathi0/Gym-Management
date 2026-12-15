using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.classes
{
    public class SessionREppository : GenaricRepository<Session>, ISessionRepository
    {
        private readonly GymDbContext _dbContext;

        public SessionREppository(GymDbContext dbContext) :base(dbContext)
        {
            this._dbContext = dbContext;
        }
        public async Task<IEnumerable<Session>> GetAllSessionsWithTrainerAsync(Expression<Func<Session, bool>>? Predicate = null, CancellationToken ct = default)
        {
            return Predicate is null ?
                 await _dbContext.Sessions.AsNoTracking().Include(S => S.Trainer).ToListAsync(ct)
                 : await _dbContext.Sessions.AsNoTracking().Include(S => S.Trainer).Where(Predicate).ToListAsync(ct);
        }

        public async Task<bool> HasTrainerConflictAsync(int trainerId, DateTime startDate, DateTime endDate, int? excludedSessionId = null, CancellationToken ct = default)
        {
            return await _dbContext.Sessions.AnyAsync(S => S.TrainerId == trainerId && S.StartDate < endDate && S.EndDate > startDate & (!excludedSessionId.HasValue || S.Id != excludedSessionId), ct);
        }
    }
}
