using Gym_Management.ViewModels.Members;

namespace Gym_Management.Services.Interfaces
{
    public interface IMemberService
    {
        
       Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
       Task<bool> createMemberAsync(CreateMembreViewModel createMember, CancellationToken ct = default);
        Task<EditMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct = default);
        Task<bool> UpdateMemberAsync(int id, EditMemberViewModel editMember, CancellationToken ct = default);
        Task<bool> DeleteMemberAsync(int id, CancellationToken ct = default);
        Task<string?> GetMemberPhotoAsync(int memberdId, CancellationToken ct = default);

    }
}
