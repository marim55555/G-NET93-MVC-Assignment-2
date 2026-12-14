using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Entities;
using GymManagementSystem.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace GymManagementSystem.Repositories
{
    public class GenericRepository<Tentity>: IGenericRepository<Tentity> where Tentity : BaseEntity
    {
        protected readonly GymDBcontext _dBcontext;
        private readonly DbSet<Tentity> _Set;

        public GenericRepository(GymDBcontext dBcontext)
        {
            _dBcontext = dBcontext;
            _Set = _dBcontext.Set<Tentity>();
        }


        public async Task<int> AddAsync(Tentity entity, CancellationToken ct)
        {
             _Set.Add(entity);
            return await SaveAllAsync(ct);
        }

        public async Task<bool> AnyAsync(Expression<Func<Tentity, bool>> predicate, CancellationToken ct)
        {
           return await _Set.AnyAsync(predicate, ct);
        }

        public async Task<int> DeleteAsync(Tentity entity, CancellationToken ct)
        {
             _Set.Remove(entity);
           return await SaveAllAsync(ct);
        }

        public async Task<Tentity?> FirstOrDefaultAsync(Expression<Func<Tentity, bool>> predicate, bool Tracking = false, CancellationToken ct = default)
        {
            return await
                  (Tracking ? _Set.FirstOrDefaultAsync(predicate, ct) : _Set.AsNoTracking().FirstOrDefaultAsync(predicate, ct));
        }


        public async Task<IEnumerable<Tentity>> GetAllAsync(Expression<Func<Tentity, bool>>? predicate = default, CancellationToken ct = default)
        {
            //return await _Set.AsNoTracking().ToListAsync(ct);
            var query = _Set.AsNoTracking();
            if (predicate is not null)
            {
                query = query.Where(predicate);
            }
            return await query.ToListAsync(ct);

        }

        public async    Task<int> UpdateAsync(CancellationToken ct)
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
    }
}
