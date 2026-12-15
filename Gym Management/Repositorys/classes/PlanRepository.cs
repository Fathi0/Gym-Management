using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.classes
{
    public class PlanRepository : GenaricRepository<Plan>,IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Plan>> GetAllAsyncPlan(Expression<Func<Plan, bool>>? Predicate, CancellationToken ct = default)
        {
            return Predicate is null ?
                await _dbContext.Plans.AsNoTracking().ToListAsync(ct)
                : await _dbContext.Plans.AsNoTracking().Where(Predicate).ToListAsync(ct);
        }
    }
}
