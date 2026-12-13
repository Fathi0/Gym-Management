using AutoMapper;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.MemberShips;

namespace Gym_Management.Services.Classes
{
    public class MemberShipService : IMemberShipService
    {
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MemberShipService(
            IMemberShipRepository memberShipRepository,
            IMapper mapper
            )
        {
            _memberShipRepository = memberShipRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberShipViewModel>> GetAllMemberShipsAsync(CancellationToken ct = default)
        {
           var memberships = await _memberShipRepository.GetAllMemberShipsWithMemberAndPlanAsync(ct:ct);
           var membershipsVieModel =  _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            return membershipsVieModel;
        }
    }
}
