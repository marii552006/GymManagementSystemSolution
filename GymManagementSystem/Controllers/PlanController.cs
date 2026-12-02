using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Reposatories.Classes;
using GymManagementSystem.Reposatories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.WebSockets;
using GymManagementSystem.ViewModels.Plan;
using GymManagementSystem.Services.Interfaces;
namespace GymManagementSystem.Controllers
{
    public class PlanController : Controller
    {

        private IPlanService _planService;

        public PlanController(IPlanService planService){
            _planService = planService;
        }
        public async Task<IActionResult> Index()
        {
           var planViewModels = await _planService.GetAllPlansAsync();
            return View(planViewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planService.GetPlanViewModelAsync(id);

            if (plan is null)
            {
                TempData["ErrorMessage"] = "This plan Can't be Edited";
                return RedirectToAction(nameof(Index));
            }           
            return View(plan);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit (int id ,UpdatePlanViewModel UpdatePlan,CancellationToken ct )
        {
            if (!ModelState.IsValid) return View(UpdatePlan);
         

            var result = await _planService.UpdatePlanAsync(id, UpdatePlan, ct);
            if (result){
                TempData["ErrorMessage"] = "This plan has memberships";
                return RedirectToAction(nameof(Index));
            }
            TempData["SuccessMessage"] = "plan updated successfully";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task <IActionResult> ToggleStatus(int id, CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (!result)
            {
                TempData["ErrorMessage"] = "This plan Can't be Deactivated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["SuccessMessage"] = "plan status updated successfully";
            }
            return RedirectToAction(nameof(Index));
        }
    } 
}
