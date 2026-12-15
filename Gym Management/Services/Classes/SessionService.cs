using AutoMapper;
using AutoMapper.Execution;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.MemberShips;
using Gym_Management.ViewModels.Sessions;

namespace Gym_Management.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public SessionService(
            ISessionRepository sessionRepository,
            ITrainerRepository trainerRepository,
            IMapper mapper
            )
        {
            this._sessionRepository = sessionRepository;
            this._trainerRepository = trainerRepository;
            this._mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSissonsAsync(CancellationToken ct = default)
        {
            var sissions = await _sessionRepository.GetAllSessionsWithTrainerAsync(ct: ct);
            var result = _mapper.Map<IEnumerable<SessionViewModel>>(sissions);
            return result;
        }
        public async Task<SessionDetailsViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var sessions = await _sessionRepository.GetAllSessionsWithTrainerAsync(S => S.Id == id, ct);
            var session = sessions.FirstOrDefault();
            if (session is null) return null;
            return _mapper.Map<SessionDetailsViewModel>(session);
        }
        public async Task<bool> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.StartDate <= DateTime.Now) return false;
            if (model.EndDate <= model.StartDate) return false;
            if (model.Capacity < 1 || model.Capacity > 25) return false;
            if (!await _trainerRepository.AnyAsync(T => T.Id == model.TrainerId, ct)) return false;
            if (await _sessionRepository.HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, ct: ct)) return false;
            var session = _mapper.Map<Session>(model);
            return await _sessionRepository.AddAsync(session, ct) > 0;
        }
        public async Task<EditSessionViewModel?> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefultAsync(S => S.Id == id, ct: ct);
            if (session is null) return null;
            if (session.Status != "Upcoming") return null;
            var sessionViewModel = _mapper.Map<EditSessionViewModel>(session);
            return sessionViewModel;
        }
        public async Task<bool> UpdateSessionAsync(int id, EditSessionViewModel model, CancellationToken ct = default)
        {
            var session = await _sessionRepository.FirstOrDefultAsync(S => S.Id == id,tracking:true, ct);
            if (session is null || session.Status != "Upcoming") return false;
            if (model.StartDate <= DateTime.Now) return false;
            if (model.EndDate <= model.StartDate) return false;
            if (model.Capacity < 1 || model.Capacity > 25) return false;
            if (!await _trainerRepository.AnyAsync(T => T.Id == model.TrainerId, ct)) return false;
            if (await _sessionRepository.HasTrainerConflictAsync(model.TrainerId, model.StartDate, model.EndDate, excludedSessionId: id, ct: ct)) return false;
            _mapper.Map(model, session);
            return await _sessionRepository.UpdateAsync(ct) > 0;
        }
        public async Task<bool> DeleteSessionAsync(int id, CancellationToken ct = default)
        {
            var session = await _sessionRepository.GetByIdAsync(id, ct);
            if (session is null) return false;
            if (session.Status == "Active") return false;
            return await _sessionRepository.DeleteAsync(session, ct) > 0;
        }
        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForMenu(CancellationToken ct = default)
        {
            var Trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<TrainerSelectViewModel>>(Trainers);

        }


    }
}
