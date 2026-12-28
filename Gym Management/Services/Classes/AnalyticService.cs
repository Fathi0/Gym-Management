using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Analytic;

namespace Gym_Management.Services.Classes
{
    public class AnalyticService : IAnalyticService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IPlanRepository _planRepository;
        private readonly ISessionRepository _sessionRepository;
        private readonly ITrainerRepository _trainerRepository;

        public AnalyticService(
            IMemberRepository memberRepository,
            IMemberShipRepository memberShipRepository,
            IPlanRepository planRepository,
            ISessionRepository sessionRepository,
            ITrainerRepository trainerRepository
            )
        {
            this._memberRepository = memberRepository;
            this._memberShipRepository = memberShipRepository;
            this._planRepository = planRepository;
            this._sessionRepository = sessionRepository;
            this._trainerRepository = trainerRepository;
        }
        public async Task<AnalyticsViewModel> GetAnalyticsDataAsync(CancellationToken ct = default)
        {
            return new AnalyticsViewModel()
            {
                TotalMembers = await _memberRepository.CountAsync(null, ct),
                ActiveMembers = await _memberRepository.CountAsync(M => M.Plans.Any(P => P.StartDate > DateTime.Now & P.EndDate > DateTime.Now), ct),
                ActivePlans = await _planRepository.CountAsync(P => P.IsActive == true, ct),
                CompletedSessions = await _sessionRepository.CountAsync(S => S.EndDate > DateTime.Now, ct),
                OnGoningSessions = await _sessionRepository.CountAsync(S => S.StartDate <= DateTime.Now && S.EndDate>DateTime.Now, ct),
                TotalTrainers = await _trainerRepository.CountAsync(null, ct),
                UpcomingSessions = await _sessionRepository.CountAsync(S => S.StartDate > DateTime.Now, ct)
            };

        }
    }
}
