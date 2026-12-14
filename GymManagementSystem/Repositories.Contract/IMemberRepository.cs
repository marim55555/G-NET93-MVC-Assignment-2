using GymManagementSystem.Entities;
using System.Linq.Expressions;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct);
        Task<Member?> GetMemberByIdWithActiveOrUpcomingMembershipAsync(int id, CancellationToken ct);

        Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate , CancellationToken ct );

        Task<int> AddAsync(Member member, CancellationToken ct);

        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool Tracking = false, CancellationToken ct = default);

        Task<int> UpdateAsync( CancellationToken ct);

        Task<int> DeleteAsync(Member member, CancellationToken ct);
    }
}
