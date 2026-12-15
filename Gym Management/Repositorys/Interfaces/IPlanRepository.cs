using Gym_Management.Entites;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.Interfaces
{
    public interface IPlanRepository : IGenaricRepository<Plan>
    {
        Task<IEnumerable<Plan>> GetAllAsyncPlan(Expression<Func<Plan, bool>>? Predicate, CancellationToken ct = default);
    }
}
