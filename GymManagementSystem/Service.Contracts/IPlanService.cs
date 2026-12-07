using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;
namespace GymManagementSystem.Service.Contracts
{
    public interface IPlanService
    {
       Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct);
       Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken ct);
       Task<bool>UpdatePlanAsync(int id, UpdatePlanViewModel planViewModel, CancellationToken ct);
        Task<bool> ToggleActivationAsync(int id, CancellationToken ct);
    }


    
}
