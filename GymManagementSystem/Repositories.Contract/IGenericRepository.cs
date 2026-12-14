using GymManagementSystem.Entities;
using System.Linq.Expressions;

namespace GymManagementSystem.Repositories.Contract
{
    public interface IGenericRepository<Tenetiy> where Tenetiy : BaseEntity
    {
        Task<IEnumerable<Tenetiy>> GetAllAsync(Expression<Func<Tenetiy , bool>> ? predicate = default ,CancellationToken ct = default);
      

        Task<bool> AnyAsync(Expression<Func<Tenetiy, bool>> predicate, CancellationToken ct);

        Task<int> AddAsync(Tenetiy entity, CancellationToken ct);

        Task<Tenetiy?> FirstOrDefaultAsync(Expression<Func<Tenetiy, bool>> predicate, bool Tracking = false, CancellationToken ct = default);

        Task<int> UpdateAsync(CancellationToken ct);

        Task<int> DeleteAsync(Tenetiy entity, CancellationToken ct);
    }
}
