using GymManagementSystem.Service.Contracts;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Service;
using GymManagementSystem.ViewModels.MemberViewModels;
namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        #region index & details 
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            else
            {
                return View(member);
            }
        }
        #endregion


        #region Create 

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct)
        {
            //model State validation
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            // bool service result validation(BV , Mapping to be added in Db using Repo)
            var resulit = await _memberService.CreateMemberAsync(model, ct);
            if (!resulit)
            {
                ModelState.AddModelError("", "Failed to create member.");
                return View(model);
            }
            //PRG Redirect to action 
            TempData["SuccessMessage"] = "Member created successfully.";
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Edit 
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id , CancellationToken ct)
        {
            //use service to get member by id and maps it to update member vm
            var memberToUpdate =await  _memberService.GetMemberToUpdateAsync(id, ct);


            //result validation 
            if (memberToUpdate is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return (RedirectToAction("Index"));
            }

            return View(memberToUpdate);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id , UpdateMemberViewModel model , CancellationToken ct)
        {
            // model state validation 
            if(!ModelState.IsValid)
            {
                return View(model);
            }
            // bool service result validation(BV , Mapping to be added in Db using Repo)'
            var result = await _memberService.UpdateMemberAsync(id, model, ct);
            if(!result)
            {
                ModelState.AddModelError("", "Failed to update member.");
                return View(model);
            }
            TempData["SuccessMessage"] = "Member updated successfully.";
            return RedirectToAction(nameof(Index));
        }




        #endregion

        #region Delete

        [HttpGet]
        public async Task<IActionResult> Delete ([FromRoute]int id ,  CancellationToken ct)
        {
            // use service (get member to show , bv not null , return)
            var member = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            //bool service result validation (not null )
            return View(member);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        [ActionName ("Delete")]
        public async Task<IActionResult>DeleteConfirmed([FromRoute]int id ,CancellationToken ct  )
        {

            // use service(get memeber from DB , bv(not null ,no upcoming or active plan , delete the tracked one dah))
            var result = await _memberService.RemoveMemberAsync(id, ct);

            if (!result)
            {
                TempData["ErrorMessage"] = "Member Cannot be deleted";

            }
            else
            {
                TempData["SuccessMessage"] = "Member Deleted Successfully";
            }

            return RedirectToAction(nameof(Index));
            //bool service result validation (not null )
        }

        #endregion

    }
}
