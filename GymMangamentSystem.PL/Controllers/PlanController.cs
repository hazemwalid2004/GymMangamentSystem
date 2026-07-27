using GymManagmentSystem.DAL.DbContexts;
using GymManagmentSystem.DAL.Repositories.Classes;
using GymManagmentSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace WebApplication1.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository planRepository;

        //private readonly IPlanRepository planRepository= new MocRepository() ;
        public PlanController(IPlanRepository planRepository)
        {
            this.planRepository = planRepository;
        }
            
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var plans = await planRepository.GetAllAsync(ct:ct);
            return View(plans);
        }
    

    public async Task<IActionResult> Details(int id,CancellationToken ct)
        {
            var plan = await planRepository.GetByIdAsync(id,ct);
            if (plan is null)
            {
                return RedirectToAction(nameof(Index));

            }
            return View(plan);
        }
    }
}
