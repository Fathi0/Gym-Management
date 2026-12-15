using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.classes
{
    public class MemberShipRepository :GenaricRepository<MemberShip>, IMemberShipRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberShipRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip, bool>>? Predicate = null, CancellationToken ct = default)
        {
            return Predicate is null ?
            await _dbContext.MemberShips.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).ToListAsync(ct)
            : await _dbContext.MemberShips.AsNoTracking().Include(M => M.Member).Include(M => M.Plan).Where(Predicate).ToListAsync(ct);

        }

        public async Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
           return await _dbContext.MemberShips.Where(M => M.MemberId == memberId && M.EndDate > now).MaxAsync(M => (DateTime?)M.EndDate,ct);
        }
    }
}
