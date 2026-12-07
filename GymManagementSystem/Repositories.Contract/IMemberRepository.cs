using GymManagementSystem.Entities;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct);
        Task<Member?> GetMemberByIdWithActiveOrUpcomingMembershipAsync(int id, CancellationToken ct);
    }
}
