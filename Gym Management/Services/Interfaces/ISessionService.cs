using Gym_Management.ViewModels.Members;
using Gym_Management.ViewModels.Sessions;
using Gym_Management.ViewModels.Trainers;

namespace Gym_Management.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSissonsAsync(CancellationToken ct = default);
        Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<EditSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int id, EditSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default);
        Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForMenu(CancellationToken ct = default);


    }
}
