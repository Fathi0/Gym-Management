using Gym_Management.Services.Classes;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Sessions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Gym_Management.Controllers
{
    [Authorize]

    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            this._sessionService = sessionService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
            var session = await _sessionService.GetAllSissonsAsync(ct);
            return View(session);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? TrainerId,CancellationToken ct = default)
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForMenu(ct),"Id","Name");
            return View(new CreateSessionViewModel() { TrainerId = TrainerId ?? 0, StartDate = DateTime.Now });
            
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateSessionViewModel createSessionViewModel , CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                var result = await _sessionService.CreateSessionAsync(createSessionViewModel, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Created Succssefuly";
                    return RedirectToAction("Index");
                }
                ModelState.AddModelError(string.Empty, "Cannot Create This Session");
            }
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForMenu(ct), "Id", "Name");
            return View(createSessionViewModel);

        }
        public async Task<IActionResult> Details(int id , CancellationToken ct = default)
        {
            var result = await _sessionService.GetSessionDetailsAsync(id, ct);

            if (result is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionToUpdateAsync(id, ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction("Index");
            }
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForMenu(ct), "Id", "Name", session.TrainerId);
            return View(session);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,EditSessionViewModel model,CancellationToken ct = default)
        {
            if (id != model.Id) return BadRequest();
            if (ModelState.IsValid)
            {
                var result = await _sessionService.UpdateSessionAsync(id, model, ct);
                if (result)
                {
                    TempData["SuccessMessage"] = "Session Updated Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Cannot Update This Session");
            }
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForMenu(ct), "Id", "Name", model.TrainerId);
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var session = await _sessionService.GetSessionDetailsAsync(id, ct);
            if(session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found";
                return RedirectToAction(nameof(Index));
            }
            if (session.Status == "Active")
            {
                TempData["ErrorMessage"] = "Cannot Delete Active Session";
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm(int id,CancellationToken ct = default)
        {
            var result = await _sessionService.DeleteSessionAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Session Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Cannot Delete This Session";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
