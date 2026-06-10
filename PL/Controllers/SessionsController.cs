using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;
        private readonly ITrainerService _trainerService;
        private readonly IUnitOfWork     _uow;

        public SessionsController(ISessionService sessionService,
                                   ITrainerService trainerService,
                                   IUnitOfWork uow)
        {
            _sessionService = sessionService;
            _trainerService = trainerService;
            _uow            = uow;
        }

        // GET: /Sessions
        public async Task<IActionResult> Index()
        {
            var sessions = await _sessionService.GetAllAsync();
            var vms = sessions.Select(s => new SessionViewModel
            {
                Id             = s.Id,
                Description    = s.Description,
                Capacity       = s.Capacity,
                StartDate      = s.StartDate,
                EndDate        = s.EndDate,
                TrainerName    = s.TrainerName,
                CategoryName   = s.CategoryName,
                AvailableSlots = s.Capacity - s.BookedCount
            });
            return View(vms);
        }

        // GET: /Sessions/Create
        public async Task<IActionResult> Create()
        {
            await PopulateDropdowns();
            return View(new CreateSessionViewModel());
        }

        // POST: /Sessions/Create — uses Result Pattern
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateSessionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdowns();
                return View(vm);
            }

            var result = await _sessionService.CreateWithResultAsync(new CreateSessionDto
            {
                Description = vm.Description,
                Capacity    = vm.Capacity,
                StartDate   = vm.StartDate,
                EndDate     = vm.EndDate,
                TrainerId   = vm.TrainerId,
                CategoryId  = vm.CategoryId
            });

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await PopulateDropdowns();
                return View(vm);
            }

            TempData["SuccessMessage"] = "Session Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Sessions/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var s = await _sessionService.GetByIdAsync(id);
            if (s is null) return NotFound();

            return View(new SessionViewModel
            {
                Id             = s.Id,
                Description    = s.Description,
                Capacity       = s.Capacity,
                StartDate      = s.StartDate,
                EndDate        = s.EndDate,
                TrainerName    = s.TrainerName,
                CategoryName   = s.CategoryName,
                AvailableSlots = s.Capacity - s.BookedCount
            });
        }

        // GET: /Sessions/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var s = await _sessionService.GetByIdAsync(id);
            if (s is null) return NotFound();

            await PopulateTrainers();
            return View(new UpdateSessionViewModel
            {
                Id          = s.Id,
                Description = s.Description,
                StartDate   = s.StartDate,
                EndDate     = s.EndDate,
                TrainerId   = s.TrainerId
            });
        }

        // POST: /Sessions/Edit — uses Result Pattern
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UpdateSessionViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                await PopulateTrainers();
                return View(vm);
            }

            var result = await _sessionService.UpdateWithResultAsync(new UpdateSessionDto
            {
                Id          = vm.Id,
                Description = vm.Description,
                Capacity    = 25,
                StartDate   = vm.StartDate,
                EndDate     = vm.EndDate,
                TrainerId   = vm.TrainerId
            });

            if (result.IsFailure)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                await PopulateTrainers();
                return View(vm);
            }

            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Sessions/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var s = await _sessionService.GetByIdAsync(id);
            if (s is null) return NotFound();
            return View();
        }

        // POST: /Sessions/DeleteConfirmed — uses Result Pattern
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var result = await _sessionService.DeleteWithResultAsync(id);

            if (result.IsFailure)
            {
                TempData["ErrorMessage"] = result.Error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Session Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdowns()
        {
            var trainers   = await _trainerService.GetAllAsync();
            var categories = await _uow.Categories.GetAllAsync();
            ViewBag.Trainers   = new SelectList(trainers,   "Id", "Name");
            ViewBag.Categories = new SelectList(categories, "Id", "CategoryName");
        }

        private async Task PopulateTrainers()
        {
            var trainers = await _trainerService.GetAllAsync();
            ViewBag.Trainers = new SelectList(trainers, "Id", "Name");
        }
    }
}
