using GymManagementSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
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
    }
}
