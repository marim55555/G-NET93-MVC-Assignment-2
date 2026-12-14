using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Service.Contracts;
using GymManagementSystem.ViewModels.PlanViewModels;
namespace GymManagementSystem.Service
{
    public class PlanService : IPlanService

    {
        private IPlanRepository _planRepository;
        private IMembership _membershipRepository;
        public PlanService(IPlanRepository planRepository , IMembership membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var Plans = await _planRepository.GetAllAsync(ct : ct);

            var PlanViewModels = Plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });
            
            return PlanViewModels;
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdate(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                
                return null;
            }
            if (await HasActiveMemberships(id, ct))
            {

                return null;

            }

            var PlanToUpdate = new UpdatePlanViewModel()
            {
                PlanName = plan.Name,
                DurationDays = plan.DurationDays,
                Description = plan.Description,
                Price = plan.Price
            };

            return PlanToUpdate;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct)
        {
            var plan = _planRepository.GetByIdAsync(id, ct).Result;
            if (plan is null || (plan.IsActive && await HasActiveMemberships(id, ct)) )
            {
                return false;
            }
            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;
            return await _planRepository.UpdateAsync(ct) > 0;

        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
               
                return false;
            }
            if (await HasActiveMemberships(id, ct))
            {
                
                return false;

            }

            plan.Price = updatedPlan.Price;
            plan.DurationDays = updatedPlan.DurationDays;
            plan.Description = updatedPlan.Description;
            plan.UpdatedAt = DateTime.Now;

            var result = await _planRepository.UpdateAsync(ct) > 0;
            return result;
        }

        private async Task<bool> HasActiveMemberships(int planId, CancellationToken ct)
        {

            var HasActivememberships = await _membershipRepository.AnyPlanAsync(m => m.PlanId == planId && m.EndDate > DateTime.Now, ct);

            return HasActivememberships;
        }   
    }
}
