using GymManagementSystem.Entities;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IPlanRepository
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct);

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct);

        Task<int> UpdateAsync(CancellationToken ct); 
    }
}
