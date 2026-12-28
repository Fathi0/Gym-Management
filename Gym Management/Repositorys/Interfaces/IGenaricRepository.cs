using Gym_Management.Entites;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.Interfaces
{
    public interface IGenaricRepository<TEntity> where TEntity : BaseEntity<int>
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> Predicate, CancellationToken ct = default);
        Task<TEntity?> FirstOrDefultAsync(Expression<Func<TEntity, bool>> Predicate, bool tracking = false, CancellationToken ct = default);
        Task<int> CountAsync(Expression<Func<TEntity, bool>>? Predicate, CancellationToken ct = default);
    }
}
