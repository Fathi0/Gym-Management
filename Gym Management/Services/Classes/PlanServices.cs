using AutoMapper;
using Gym_Management.Entites;
using Gym_Management.Repositorys.classes;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Plans;

namespace Gym_Management.Services.Classes
{
    public class PlanServices : IPlanServices
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public PlanServices(
            IPlanRepository planRepository,
            IMemberShipRepository memberShipRepository,
            IMapper mapper
            )
        {
            _planRepository = planRepository;
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);
            var planViewModels = _mapper.Map<IEnumerable<PlanViewModel>>(plans);
            return planViewModels;
        }

        public async Task<EditPlanViewModel> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return null;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return null;
            var planViewModel = _mapper.Map<EditPlanViewModel>(plan);
            return planViewModel;
        }

        public async Task<bool> ToggleActivateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null) return false;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;
            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id,EditPlanViewModel viewModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive) return false;
            var flag = await _memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;
            _mapper.Map(viewModel, plan);
            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0) return true;
            return false;
        }
    }
}
