using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Repositories.Contract;
namespace GymManagementSystem.Repositories
{
    public class PlanRepository : IPlanRepository
    {
        private GymDBcontext _dbcontext;
        public PlanRepository(GymDBcontext dbcontext)
        {
            _dbcontext = dbcontext;

        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct)
        {
            var plans = await _dbcontext.Plans.AsNoTracking().ToListAsync(ct);
            return plans;
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dbcontext.Plans.FindAsync([id], ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct)
        {
            try
            {
                return await _dbcontext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine(ex);
                return 0;
            }
        }
    }
}
