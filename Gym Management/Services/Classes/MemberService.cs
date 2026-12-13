using AutoMapper;
using Gym_Management.Entites;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Members;

namespace Gym_Management.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMemberShipRepository _memberShipRepository;
        private readonly IMapper _mapper;

        public MemberService(
            IMemberRepository memberRepository,
            IMemberShipRepository memberShipRepository,
            IMapper mapper
            
            )
        {
            _memberRepository = memberRepository;
            this._memberShipRepository = memberShipRepository;
            this._mapper = mapper;
        }

        public async Task<bool> createMemberAsync(CreateMembreViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;
            var member = _mapper.Map<Member>(createMember);
            return await _memberRepository.AddAsync(member) > 0;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
          var member = await  _memberRepository.FirstOrDefultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;
           var flag = await _memberShipRepository.AnyAsync(M => M.MemberId == id&&M.EndDate>DateTime.Now);
            if (flag) return false;
            return await _memberRepository.DeleteAsync(member, ct) > 0;

        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            //var memberViewModels =  members.Select(M => new MemberViewModel()
            // {
            //     Id = M.Id,
            //     Name = M.Name,
            //     Email = M.Email,
            //     Phone = M.Phone,
            //     Gender = M.Gender.ToString()
            // });
          var memberViewModels =  _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return memberViewModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default)
        {
           var member = await _memberRepository.GetByIdAsync(id, ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            return memberViewModel;
        }

        public async Task<EditMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default)
        {
           var member = await _memberRepository.FirstOrDefultAsync(M => M.Id == id,false, ct: ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<EditMemberViewModel>(member);
            return memberViewModel;
        }

        public async Task<bool> UpdateMemberAsync(int id, EditMemberViewModel editMember, CancellationToken ct = default)
        {
           var member= await _memberRepository.FirstOrDefultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;
            if (await _memberRepository.AnyAsync(M => M.Email == editMember.Email && M.Id != id, ct)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == editMember.Phone && M.Id != id, ct)) return false;
            _mapper.Map(editMember, member);
            return await _memberRepository.UpdateAsync(ct) > 0;

        }
    }
}
