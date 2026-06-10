using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class TrainersController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainersController(ITrainerService trainerService)
            => _trainerService = trainerService;

        // GET: /Trainers
        public async Task<IActionResult> Index()
        {
            var trainers = await _trainerService.GetAllAsync();
            var vms = trainers.Select(t => new TrainerIndexViewModel
            {
                Id          = t.Id,
                Name        = t.Name,
                Email       = t.Email,
                Phone       = t.Phone,
                Specialties = t.Specialties.ToString()
            });
            return View(vms);
        }

        // GET: /Trainers/Create
        public IActionResult Create() => View(new TrainerCreateViewModel());

        // POST: /Trainers/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainerCreateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _trainerService.CreateAsync(new CreateTrainerDto
            {
                Name           = vm.Name,
                Email          = vm.Email,
                Phone          = vm.Phone,
                DateOfBirth    = vm.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Gender         = vm.Gender,
                BuildingNumber = vm.BuildingNumber.ToString(),
                Street         = vm.Street,
                City           = vm.City,
                Specialties    = vm.Specialties
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Trainer Added Successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainers/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var t = await _trainerService.GetByIdAsync(id);
            if (t is null) return NotFound();

            return View(new TrainerDetailsViewModel
            {
                Id          = t.Id,
                Name        = t.Name,
                Email       = t.Email,
                Phone       = t.Phone,
                Gender      = t.Gender.ToString(),
                DateOfBirth = t.DateOfBirth.ToString("dd MMM yyyy"),
                Specialties = t.Specialties.ToString(),
                Address     = $"{t.BuildingNumber}, {t.Street}, {t.City}"
            });
        }

        // GET: /Trainers/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var t = await _trainerService.GetByIdAsync(id);
            if (t is null) return NotFound();

            return View(new TrainerEditViewModel
            {
                Id            = t.Id,
                Name          = t.Name,
                Email         = t.Email,
                Phone         = t.Phone,
                BuildingNumber = int.TryParse(t.BuildingNumber, out var bn) ? bn : 0,
                City          = t.City,
                Street        = t.Street,
                Specialties   = t.Specialties
            });
        }

        // POST: /Trainers/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(TrainerEditViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _trainerService.UpdateAsync(new UpdateTrainerDto
            {
                Id             = vm.Id,
                Email          = vm.Email,
                Phone          = vm.Phone,
                BuildingNumber = vm.BuildingNumber.ToString(),
                Street         = vm.Street,
                City           = vm.City,
                Specialties    = vm.Specialties
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Trainer Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Trainers/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var t = await _trainerService.GetByIdAsync(id);
            if (t is null) return NotFound();

            ViewBag.TrainerName = t.Name;
            return View();
        }

        // POST: /Trainers/DeleteConfirmed
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _trainerService.DeleteAsync(id);

            if (!success)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Trainer Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
