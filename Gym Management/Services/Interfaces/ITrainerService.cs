using Gym_Management.ViewModels.Members;
using Gym_Management.ViewModels.Trainers;

namespace Gym_Management.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> createTrainerAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default);
        Task<EditTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int id, EditTrainerViewModel editTrainer, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default);

    }
}
