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
        private readonly IAttachmentService _attachmentService;

        public MemberService(
            IMemberRepository memberRepository,
            IMemberShipRepository memberShipRepository,
            IMapper mapper,
            IAttachmentService attachmentService
            
            )
        {
            _memberRepository = memberRepository;
            this._memberShipRepository = memberShipRepository;
            this._mapper = mapper;
            this._attachmentService = attachmentService;
        }

        public async Task<bool> createMemberAsync(CreateMembreViewModel createMember, CancellationToken ct = default)
        {
            if (await _memberRepository.AnyAsync(M => M.Email == createMember.Email)) return false;
            if (await _memberRepository.AnyAsync(M => M.Phone == createMember.Phone)) return false;
            using var stream = createMember.PhotoFile.OpenReadStream();
           var photo =  await _attachmentService.UploadAsync(stream,createMember.PhotoFile.FileName, "MembersPhotos", ct);
            var member = _mapper.Map<Member>(createMember);
            member.Photo = photo;
            var result = await _memberRepository.AddAsync(member) > 0;
            if(result == false)
            {
                _attachmentService.Delete(member.Photo, "MembersPhotos");
            }
            return result;
        }

        public async Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default)
        {
          var member = await  _memberRepository.FirstOrDefultAsync(M => M.Id == id, true, ct);
            if (member is null) return false;
           var flag = await _memberShipRepository.AnyAsync(M => M.MemberId == id&&M.EndDate>DateTime.Now);
            if (flag) return false;
            var result =  await _memberRepository.DeleteAsync(member, ct) > 0;
            if(result && member.Photo is not null)
            {
                _attachmentService.Delete(member.Photo, "MembersPhotos");
            }
            return result;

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
           var member = await _memberRepository.GetmemberWithCurrentPlansMemberShipAsync(id,DateTime.Now, ct);
            if (member is null) return null;
            var memberViewModel = _mapper.Map<MemberDetailsViewModel>(member);
            return memberViewModel;
        }

        public async Task<string?> GetMemberPhotoAsync(int memberdId, CancellationToken ct = default)
        {
           return await _memberRepository.GetPhoeoAsync(memberdId, ct);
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
