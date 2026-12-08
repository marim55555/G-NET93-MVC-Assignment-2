using GymManagementSystem.Service.Contracts;
using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.Service;
namespace GymManagementSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
           var members = await _memberService.GetAllMemberAsync(ct);
            return View(members);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id , CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsWithPlanAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found.";
                return RedirectToAction("Index");
            }
            else
            {
                return View(member);
            }
        }
            
    }
}
