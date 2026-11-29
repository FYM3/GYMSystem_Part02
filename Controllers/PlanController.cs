using GYMSystem_Part02.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GYMSystem_Part02.Controllers
{
    public class PlanController : Controller
    {
        private readonly GymDBContext context = new GymDBContext();

        public async Task<IActionResult> Index()
        {
            var Plans = await context.Plans.ToListAsync();
            return View(Plans);
        }
    }
}
