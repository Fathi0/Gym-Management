using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.MemberShips;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Management.Controllers
{
    [Authorize]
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
        [HttpGet]
        public async Task<IActionResult> Create(int? memberId,CancellationToken ct = default)
        {
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct),"Id","Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct),"Id","Name");
            return View(new CreateMemberShipViewModel() { MemberId =memberId ?? 0 ,StartDate = DateTime.Today });
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel createMemberShip,CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await _memberShipService.CreateMemberShipAsync(createMemberShip, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "MemberShip Created Succssefuly";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Cannot Create This MemberShip");
            }
            ViewBag.Members = new SelectList(await _memberShipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _memberShipService.GetPlansForDropDownAsync(ct), "Id", "Name");
            return View(createMemberShip);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct = default)
        {
           var result = await _memberShipService.CancelMemberShipAsync(id, ct);
            if(result)
                TempData["SuccessMessage"] = "MemberShip Canceld Succssefuly";
            else
                TempData["ErrorMessage"] = "Cannot Canceld This MemberShip";

            return RedirectToAction("Index");
        }
    }
}
