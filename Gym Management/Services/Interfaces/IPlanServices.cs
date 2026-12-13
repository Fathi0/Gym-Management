using Gym_Management.ViewModels.Plans;

namespace Gym_Management.Services.Interfaces
{
    public interface IPlanServices
    {
       Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
       Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default);
       Task<bool> UpdatePlanAsync(int id,EditPlanViewModel viewModel, CancellationToken ct = default);
        Task<bool> ToggleActivateAsync(int id, CancellationToken ct = default);
    }
}
