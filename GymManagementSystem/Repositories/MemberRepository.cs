using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
namespace GymManagementSystem.Repositories
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDBcontext _dBcontext;

        public MemberRepository(GymDBcontext dBcontext)
        {
            _dBcontext = dBcontext;
        }
        public async Task<IEnumerable<Member>> GetAllMemberAsync(CancellationToken ct)
        {
            return await _dBcontext.Members.AsNoTracking().ToListAsync(ct);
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
