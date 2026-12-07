using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.ViewModels;
using GymManagementSystem.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using GymManagementSystem.Service.Contracts;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {
     private readonly IPlanService _planService;
        public PlanController(IPlanService planservice)
        {
             _planService = planservice;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            
            var PlanViewModels = await _planService.GetAllPlansAsync(ct);   
            return View(PlanViewModels);

        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct)
        {
            
            var PlanToUpdate = await _planService.GetPlanToUpdate(id, ct);  
            if(PlanToUpdate is null)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive or has active memberships";
                return RedirectToAction(nameof(Index));
              
            }

            return View(PlanToUpdate);



        }


        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id , UpdatePlanViewModel updatedPlan , CancellationToken ct)
        {



            if (!ModelState.IsValid)
            {
                return View(updatedPlan);

            }
            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update the plan. Please try again.");
                return View(updatedPlan);
            }

        }



        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> ToggleStatus (int id , CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Plan status toggled successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to toggle plan status. The plan may not exist or has active memberships.";
            }

            return RedirectToAction(nameof(Index));
        }
            
    }
}

