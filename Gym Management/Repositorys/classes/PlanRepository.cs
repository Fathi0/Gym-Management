using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management.Repositorys.classes
{
    public class PlanRepository : GenaricRepository<Plan>,IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
