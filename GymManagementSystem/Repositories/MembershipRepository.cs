using Microsoft.AspNetCore.Server.Kestrel.Core.Features;
using System.Linq.Expressions;
using GymManagementSystem.Entities;
using GymManagementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Repositories.Contract;
namespace GymManagementSystem.Repositories
{
    public class MembershipRepository :GenericRepository<Membership> , IMembership
    {
        

        public MembershipRepository(GymDBcontext dbcontext):base(dbcontext)
        {
           
        }
        public async Task<bool> AnyPlanAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _dBcontext.Memberships.AnyAsync(predicate, ct);
        }

        public async Task<DateTime?> GetLatestMemberShipEndDate(int memberid, CancellationToken ct)
        {
            return await _dBcontext.Memberships.Where(ms => ms.MemberId == memberid && ms.EndDate > DateTime.Now)
                 .MaxAsync(ms => (DateTime?)ms.EndDate);
        }

        public async Task<IEnumerable<Membership>> GetMembershipsWithPlanAndMembersAsync(CancellationToken ct)
        {
            return await _dBcontext.Memberships
                .Include(ms => ms.plan)
                .Include(ms => ms.member)
                .OrderBy(ms => ms.StartDate)
                .ToListAsync(ct);
        }




    }
}
