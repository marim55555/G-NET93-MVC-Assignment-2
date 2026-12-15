using System.Linq.Expressions;
using GymManagementSystem.Entities;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IMembership : IGenericRepository<Membership>
    {
        Task<bool> AnyPlanAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct);

        Task<IEnumerable<Membership>> GetMembershipsWithPlanAndMembersAsync(CancellationToken ct);
        Task<DateTime?> GetLatestMemberShipEndDate(int memberid, CancellationToken ct);

   
    }
}
