using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace GymManagementSystem.Repositories
{
    public class MemberRepository : GenericRepository<Member> , IMemberRepository
    {
     

        public MemberRepository(GymDBcontext dBcontext) : base(dBcontext)
        {
            
        }      

        public async Task<Member?> GetMemberByIdWithActiveOrUpcomingMembershipAsync(int id, CancellationToken ct)
        {
            return await _dBcontext.Members.
             Include(m => m.MemberSubscriptions.
             Where(ms => ms.EndDate > DateTime.Now)
             .OrderBy(ms => ms.StartDate)
             .Take(1))
             .ThenInclude(ms => ms.plan)
             .FirstOrDefaultAsync(m => m.Id == id , ct);

        }

  
     
   
    }
}
