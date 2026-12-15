using Gym_Management.Entites;
using System.Linq.Expressions;

namespace Gym_Management.Repositorys.Interfaces
{
    public interface IMemberRepository : IGenaricRepository<Member>
    {
       Task<Member?> GetmemberWithCurrentPlansMemberShipAsync(int memberId,DateTime now, CancellationToken ct = default);
        Task<string?> GetPhoeoAsync(int memberId, CancellationToken ct = default);
    }
}
