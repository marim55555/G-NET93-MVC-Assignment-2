using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Repositories.Contract;
namespace GymManagementSystem.Repositories
{
    public class PlanRepository :GenericRepository<Plan> ,  IPlanRepository 
    {
     
        public PlanRepository(GymDBcontext dbcontext):base(dbcontext)
        {

        }


        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct)
        {
            return await _dBcontext.Plans.FindAsync([id], ct);
        }

      
    }
}
