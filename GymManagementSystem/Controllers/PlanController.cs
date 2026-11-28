using Microsoft.AspNetCore.Mvc;

using Microsoft.EntityFrameworkCore;
using GymManagementSystem.Contexts;
namespace GymManagementSystem.Controllers
{
    public class PlanController :  Controller
    {
       private GymDBcontext dBcontext = new GymDBcontext();
        public async Task<IActionResult> Index()
        {
            var Plans  =  await dBcontext.Plans.ToListAsync();
            return View(Plans);
            
        }

    }
}
