using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.classes
{
    public class TrainerRepository :GenaricRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }



    }
}
