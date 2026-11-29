using System.Linq.Expressions;
using GymManagementSystem.Entities;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IMembership
    {
        Task<bool> AnyPlanAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct);
    }
}
