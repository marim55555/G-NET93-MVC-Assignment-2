using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
        private IPlanRepository _planRepository;
        private IMembership _membershipRepository;
        public PlanController(IPlanRepository planRepository, IMembership membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Plans = await _planRepository.GetAllAsync(ct);
            return View(Plans);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive";
                return RedirectToAction(nameof(Index));
            }
            var HasActivememberships = await _membershipRepository.AnyPlanAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);
            if (HasActivememberships)
            {
                TempData["ErrorMessage"] = "Cannot edit plan with active memberships";
                return RedirectToAction(nameof(Index));

            }

            return View(plan);



        }
    }
}

