using AutoMapper;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.MemberShips;

namespace Gym_Management.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;
        private readonly IMemberRepository _memberRepository;
        private readonly IPlanRepository _planRepository;

        public MemberShipService(
            IMemberShipRepository memberShipRepository,
            IMapper mapper,
            IMemberRepository memberRepository,
            IPlanRepository planRepository
            )
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
            this._memberRepository = memberRepository;
            this._planRepository = planRepository;
        }

        public async Task<bool> CancelMemberShipAsync(int id, CancellationToken ct = default)
        {
           var memberShip = await _memberShipRepository.FirstOrDefultAsync(Mp => Mp.Id == id && Mp.EndDate > DateTime.Now, ct:ct);
            if (memberShip is null) return false;
            if (memberShip.StartDate > DateTime.Now)
            {
               return await _memberShipRepository.DeleteAsync(memberShip,ct)>0;
            }
            else
            {
                memberShip.EndDate = DateTime.Now;
                memberShip.UpdateAt = DateTime.Now;
                return await _memberShipRepository.UpdateAsync(ct) > 0;
            }
        }

        public async Task<bool> CreateMemberShipAsync(CreateMemberShipViewModel createMemberShip, CancellationToken ct = default)
        {
            if (!await _memberRepository.AnyAsync(M => M.Id == createMemberShip.MemberId, ct)) return false;
            var plan = await _planRepository.GetByIdAsync(createMemberShip.PlanId, ct);
            if (plan is null || !plan.IsActive) return false;
            var startDate = createMemberShip.StartDate ?? DateTime.Now;
            if (startDate.Date < DateTime.Now.Date)
                return false;
            var letestEndDate = await _memberShipRepository.GetLatestEndDateAsync(createMemberShip.MemberId, DateTime.Now, ct);
            if (letestEndDate.HasValue && startDate < letestEndDate.Value)
                startDate = letestEndDate.Value;
            var membership = new MemberShip()
            {
                MemberId = createMemberShip.MemberId,
                PlanId = createMemberShip.PlanId,
                StartDate = startDate,
                EndDate = startDate.AddDays(plan.DurationDays)
            };
            return await _memberShipRepository.AddAsync(membership, ct) > 0;
        }

        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
           var memberships = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct:ct);
           var membershipsVieModel =  _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            return membershipsVieModel;
        }

        public async Task<IEnumerable<MemberSelectViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
           var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map <IEnumerable<MemberSelectViewModel>>(members);
            
        }

        public async Task<IEnumerable<PlanSelectViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsyncPlan(P=>P.IsActive == true,ct);
            return _mapper.Map<IEnumerable<PlanSelectViewModel>>(plans);
        }
    }
}
