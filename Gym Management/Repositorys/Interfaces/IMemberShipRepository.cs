using Gym_Management.Entites;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.Interfaces
{
    public interface IMemberShipRepository : IGenaricRepository<MemberShip>
    {
       Task<IEnumerable<MemberShip>> GetAllMemberShipsWithMemberAndPlanAsync(Expression<Func<MemberShip,bool>>? Predicate = null,CancellationToken ct = default);
        Task<DateTime?> GetLatestEndDateAsync(int memberId, DateTime now, CancellationToken ct = default);
    }
}
