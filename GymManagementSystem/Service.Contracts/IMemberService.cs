using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Service.Contracts
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct);
        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id, CancellationToken ct);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct);  
        
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int id, CancellationToken ct);

        Task<bool> UpdateMemberAsync(int id , UpdateMemberViewModel model, CancellationToken ct);

        Task<bool> RemoveMemberAsync(int id, CancellationToken ct);
    }
}
