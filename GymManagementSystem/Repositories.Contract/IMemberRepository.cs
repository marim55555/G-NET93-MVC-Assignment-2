using GymManagementSystem.Entities;
using System.Linq.Expressions;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IMemberRepository : IGenericRepository<Member>
    {
       
        Task<Member?> GetMemberByIdWithActiveOrUpcomingMembershipAsync(int id, CancellationToken ct);

     
    }
}
