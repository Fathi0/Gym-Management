using Gym_Management.ViewModels.MemberShips;

namespace Gym_Management.Services.Interfaces
{
    public interface IMemberShipService
    {
       Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
       Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default);
       Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default);
        Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default);

    }
}
