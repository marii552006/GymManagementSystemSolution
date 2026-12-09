using GymManagementSystem.Services.Classes;
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViewModels.MemberShips;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Cryptography;

namespace GymManagementSystem.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var memberShips = await _memberShipService.GetAllMemberShipsAsync(ct);
            return View(memberShips);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? memberId,CancellationToken ct)
        {
            await PopulateDropDownsAsync(ct);
            return View(new CreateMembershipViewModel(){ MemberId = memberId ?? 0 , StartDate = DateTime.Now });
        }

        private async Task PopulateDropDownsAsync(CancellationToken ct)
        {
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownsAsync(ct);
                return View(model);
            }
            
            var result = await _memberShipService.CreateMemberShipAsync(model, ct);
            if (result)
            {
               TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }
            else {
            ModelState.AddModelError(string.Empty, "Failed to create membership. Please check the details and try again.");
            await PopulateDropDownsAsync(ct);
            return View(model); 
            }
        }

        [HttpPost]
        public async Task<IActionResult> Cancel (int memberId, CancellationToken ct)
        {
           var result = await _memberShipService.CancelMemberShipsAsync(memberId, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Membership canceled successfully.";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please check the details and try again.";
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
