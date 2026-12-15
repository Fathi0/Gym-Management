using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.classes
{
    public class MemberRepository :GenaricRepository<Member> , IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Member?> GetmemberWithCurrentPlansMemberShipAsync(int memberId, DateTime now, CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking()
                .Include(M=>M.Plans.Where(mp=>mp.EndDate>now).OrderBy(mp=>mp.StartDate).Take(1))
                .ThenInclude(mp=>mp.Plan)
                .FirstOrDefaultAsync(M=>M.Id==memberId,ct);
        }

        public async Task<string?> GetPhoeoAsync(int memberId, CancellationToken ct = default)
        {
            return await _dbContext.Members.AsNoTracking().Where(M => M.Id == memberId).Select(M => M.Photo).FirstOrDefaultAsync(ct);
        }
    }  
}
