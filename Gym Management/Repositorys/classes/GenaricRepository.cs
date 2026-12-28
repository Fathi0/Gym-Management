using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.classes
{
    public class GenaricRepository<TEntity> : IGenaricRepository<TEntity> where TEntity : BaseEntity<int>
    {
        private readonly GymDbContext _dbContext;

        public GenaricRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
        {
           return await _dbContext.Set<TEntity>().AsNoTracking().ToListAsync();
        }
        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().FindAsync(id, ct);
        }
        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Add(entity);
            return await SaveAsync(ct);
        }
        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }
        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            return await SaveAsync(ct);
        }
        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> Predicate, CancellationToken ct = default)
        {
            return await _dbContext.Set<TEntity>().AnyAsync(Predicate, ct);
        }
        public async Task<TEntity?> FirstOrDefultAsync(Expression<Func<TEntity, bool>> Predicate, bool tracking = false, CancellationToken ct = default)
        {
            return tracking ?
                await _dbContext.Set<TEntity>().FirstOrDefaultAsync(Predicate, ct)
                : await _dbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(Predicate, ct);
        }
        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
                return await _dbContext.SaveChangesAsync(ct);
            }
            catch(DbUpdateException ex )
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? Predicate, CancellationToken ct = default)
        {
           return Predicate is null ? await _dbContext.Set<TEntity>().CountAsync() : await _dbContext.Set<TEntity>().CountAsync(Predicate,ct);
        }
    }
}
