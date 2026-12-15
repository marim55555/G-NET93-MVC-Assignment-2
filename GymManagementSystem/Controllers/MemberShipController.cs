using GymManagementSystem.Service;
using GymManagementSystem.Service.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Reflection.Metadata.Ecma335;
using GymManagementSystem.ViewModels.MemberShipViewModels;

namespace GymManagementSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMembershipService _memberShipservice ;
        public MemberShipController(IMembershipService membershipService)
        {
            _memberShipservice = membershipService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberships = await _memberShipservice.GetAllMembershipAsync( ct);

            return View(memberships);
        }


        [HttpGet]
        public  async Task<IActionResult> Create (int ? memberId, CancellationToken ct)
        {
            await PopulateDropDown(ct); return View(new CreateMembershipViewModel() { MemberId = memberId ?? 0, StartDate = DateTime.Now });
        }

        private async Task PopulateDropDown(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _memberShipservice.GetAllMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipservice.GetAllPlansForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create (CreateMembershipViewModel model , CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
               await PopulateDropDown(ct);
                return View(model);
                    
            }
            var result = await _memberShipservice.CreateMembershipAsync(model , ct);

            if(!result)
            {
                ModelState.AddModelError("", "membership Cannot be created");
                await PopulateDropDown(ct);
                return View(model);
            }
            return RedirectToAction(nameof(Index));

     
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancel(int id, CancellationToken ct)
        {
            // get service result 
            var result = await _memberShipservice.CancelMemberShipAsync(id, ct);

            // validate it result 

            if (!result)
            {
                TempData["ErroMessage"] = "Memebership cannot be canceld";
            }
            else
            {
                TempData["SuccessMessage"] = "Membership canceld successfully";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
