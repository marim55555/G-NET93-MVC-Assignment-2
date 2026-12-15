using GymManagementSystem.Entities;
using Microsoft.AspNetCore.Mvc;
namespace GymManagementSystem.Repositories.Contract
{
    public interface IPlanRepository : IGenericRepository<Plan>
    {
   

        Task<Plan?> GetByIdAsync(int id, CancellationToken ct);


    }
}
