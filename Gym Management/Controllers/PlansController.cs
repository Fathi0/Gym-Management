using Gym_Management.Contexts;
using Gym_Management.Entites;
using Gym_Management.Repositorys.classes;
using Gym_Management.Repositorys.Interfaces;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Plans;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanServices _planServices;

        public PlansController(
                IPlanServices planServices
            )
        {

            _planServices = planServices;
        }
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var planViewModels = await _planServices.GetAllPlansAsync(ct);
            return View(planViewModels);
        }
        [HttpGet]
        [Authorize(Roles ="SuperAdmin")]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var planViewModel = await _planServices.GetPlanToUpdateAsync(id, ct);
            if (planViewModel is null)
            {
                TempData["ErrorMessage"] = "This plan Cannot Updated";
                return RedirectToAction("Index");
            }
            return View(planViewModel);
        }
        [ValidateAntiForgeryToken]
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan);
           var result = await _planServices.UpdatePlanAsync(id, plan, ct);
            if (result)
            {
                TempData["SuccsessMessage"] = "Plan Updated Succsusfly";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Faild To Update");
                return View(plan);
            }
        }
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
          var result = await  _planServices.ToggleActivateAsync(id, ct);
            if (result)
            {
                TempData["SuccsessMessage"] = "Plan Status Change";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild Change plan Status";
            }
            return RedirectToAction("Index");

        }
    }
}
