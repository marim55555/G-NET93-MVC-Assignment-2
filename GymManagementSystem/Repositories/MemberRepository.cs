using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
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

        public async Task<int> AddAsync(Member member, CancellationToken ct)
        {
            await _dBcontext.Members.AddAsync(member, ct); 
            return await SaveAllAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct)
        {
            return await _dBcontext.Members.AnyAsync(predicate, ct);
        }

        public async Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return await (Tracking ? _dBcontext.Members.FirstOrDefaultAsync(predicate, ct) : _dBcontext.Members.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }

        public async  Task<int> UpdateAsync(CancellationToken ct)
        {
            return await SaveAllAsync(ct);
        }

        private async Task<int> SaveAllAsync(CancellationToken ct)
        {
            try
            {
                return await _dBcontext.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }

        public async Task<int> DeleteAsync(Member member, CancellationToken ct)
        {
           
             _dBcontext.Members.Remove(member);
            return await SaveAllAsync(ct);
        }
    }
}
