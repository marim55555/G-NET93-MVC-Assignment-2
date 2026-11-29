using Microsoft.AspNetCore.Server.Kestrel.Core.Features;
using System.Linq.Expressions;
using GymManagementSystem.Entities;
using GymManagementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Repositories.Contract;
namespace GymManagementSystem.Repositories
{
    public class MembershipRepository : IMembership
    {
        private readonly GymDBcontext _dbcontext;

        public MembershipRepository(GymDBcontext dbcontext)
        {
            _dbcontext = dbcontext;
        }
        public async Task<bool> AnyPlanAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct)
        {
            return await _dbcontext.Memberships.AnyAsync(predicate, ct);
        }

   
    }
}
