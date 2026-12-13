using AutoMapper;
using Gym_Management.Entites;
using Gym_Management.Repositorys.classes;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Trainers;

namespace Gym_Management.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(
            ITrainerRepository trainerRepository,
            IMapper mapper

            )
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> createTrainerAsync(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(T => T.Email == createTrainer.Email)) return false;
            if (await _trainerRepository.AnyAsync(T => T.Phone == createTrainer.Phone)) return false;
            var trainer = _mapper.Map<Trainer>(createTrainer);
            return await _trainerRepository.AddAsync(trainer) > 0;

        }

        public async Task<bool> DeleteTrainerAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefultAsync(T => T.Id == id, true, ct);
            if (trainer is null) return false;
            return await _trainerRepository.DeleteAsync(trainer, ct) > 0;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var Trainers = await _trainerRepository.GetAllAsync(ct);
            var trainerViewModels = _mapper.Map<IEnumerable<TrainerViewModel>>(Trainers);
            return trainerViewModels;
        }

        public async Task<TrainerDetailsViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.GetByIdAsync(id, ct);
            if (trainer is null) return null;
            var trainerViewModel = _mapper.Map<TrainerDetailsViewModel>(trainer);
            return trainerViewModel;
        }

        public async Task<EditTrainerViewModel?> GetTrainerToUpdateAsync(int id, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefultAsync(T => T.Id == id, ct: ct);
            if (trainer is null) return null;
            var trainerViewModel = _mapper.Map<EditTrainerViewModel>(trainer);
            return trainerViewModel;
        }

        public async Task<bool> UpdateTrainerAsync(int id, EditTrainerViewModel editTrainer, CancellationToken ct = default)
        {
            var trainer = await _trainerRepository.FirstOrDefultAsync(T => T.Id == id, true, ct);
            if (trainer is null) return false;
            if (await _trainerRepository.AnyAsync(T => T.Email == editTrainer.Email && T.Id != id, ct)) return false;
            if (await _trainerRepository.AnyAsync(T => T.Phone == editTrainer.Phone && T.Id != id, ct)) return false;
            _mapper.Map(editTrainer, trainer);
            return await _trainerRepository.UpdateAsync(ct) > 0;
        }
    }
}
