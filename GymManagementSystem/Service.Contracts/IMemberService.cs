using GymManagementSystem.ViewModels.MemberViewModels;

namespace GymManagementSystem.Service.Contracts
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct);
        Task<MemberDetailsViewModel?> GetMemberDetailsWithPlanAsync(int id, CancellationToken ct);
    }
}
