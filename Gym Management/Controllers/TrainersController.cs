using Gym_Management.Services.Classes;
using Gym_Management.Services.Interfaces;
using Gym_Management.ViewModels.Members;
using Gym_Management.ViewModels.Trainers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainersController:Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            var result = await _trainerService.GetAllTrainersAsync(ct);
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct = default)
        {
            var result = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if(result is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";

            }
            return View(result);
        }
        [HttpGet]
        public IActionResult Create(CancellationToken ct = default)
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel createTrainer, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(createTrainer);
            var result = await _trainerService.createTrainerAsync(createTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Email Or Phone Alradu Exist");
                return View(createTrainer);
            }
            TempData["SuccessMessage"] = "Trainer Created Successfuly";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct = default)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if(trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction("Index");

            }
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id, EditTrainerViewModel editTrainer,CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(editTrainer);
            var result = await _trainerService.UpdateTrainerAsync(id, editTrainer, ct);
            if (!result)
            {
                ModelState.AddModelError(string.Empty, "Faild To Update Trainer");
                return View(editTrainer);
            }
            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction("Details", new { id = id });
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id,CancellationToken ct = default)
        {
            var trainerViewModel = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if(trainerViewModel is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found";
                return RedirectToAction("Index");
            }
            return View(trainerViewModel);
        }
        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id,CancellationToken ct = default)
        {
            var result = await _trainerService.DeleteTrainerAsync(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Faild To Deleted ";

            }
            return RedirectToAction("Index");
        }
    }
}
