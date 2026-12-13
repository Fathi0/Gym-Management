using Gym_Management.ViewModels.MemberShips;

namespace Gym_Management.Services.Interfaces
{
    public interface IMemberShipService
    {
       Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default);
    }
}
