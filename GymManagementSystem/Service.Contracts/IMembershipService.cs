using GymManagementSystem.ViewModels.MemberShipViewModels;

namespace GymManagementSystem.Service.Contracts
{
    public interface IMembershipService
    {
        Task<IEnumerable<MemberShipViewModel>> GetAllMembershipAsync(CancellationToken ct = default);

        Task<IEnumerable<PlanSelectListViewModel>> GetAllPlansForDropDownAsync(CancellationToken ct = default);
        Task<IEnumerable<MemberSelectListViewModel>> GetAllMembersForDropDownAsync(CancellationToken ct = default);
        Task<bool> CreateMembershipAsync( CreateMembershipViewModel model, CancellationToken ct = default);

        Task<bool> CancelMemberShipAsync(int id , CancellationToken ct);
    }
}
