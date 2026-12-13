using Gym_Management.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management.Controllers
{
    public class MemberShipsController : Controller
    {
        private readonly IMemberShipService _memberShipService;

        public MemberShipsController(IMemberShipService memberShipService)
        {
            _memberShipService = memberShipService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
           var memberShips = await _memberShipService.GetAllMemberShipsAsync(ct);
            
            return View(memberShips);
        }
    }
}
