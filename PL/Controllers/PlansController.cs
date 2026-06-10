using BLL.DTOs;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
            => _planService = planService;

        // GET: /Plans
        public async Task<IActionResult> Index()
        {
            var plans = await _planService.GetAllAsync();
            var vms = plans.Select(p => new PlanIndexViewModel
            {
                Id           = p.Id,
                Name         = p.Name,
                Description  = p.Description,
                DurationDays = p.DurationDays,
                Price        = p.Price,
                IsActive     = p.IsActive
            });
            return View(vms);
        }

        // GET: /Plans/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _planService.GetByIdAsync(id);
            if (plan is null) return NotFound();

            return View(new PlanDetailsViewModel
            {
                Id           = plan.Id,
                Name         = plan.Name,
                Description  = plan.Description,
                DurationDays = plan.DurationDays,
                Price        = plan.Price,
                IsActive     = plan.IsActive
            });
        }

        // GET: /Plans/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var plan = await _planService.GetByIdAsync(id);
            if (plan is null) return NotFound();

            return View(new PlanEditViewModel
            {
                Id           = plan.Id,
                PlanName     = plan.Name,
                Description  = plan.Description,
                DurationDays = plan.DurationDays,
                Price        = plan.Price
            });
        }

        // POST: /Plans/Edit
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PlanEditViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _planService.UpdateAsync(new UpdatePlanDto
            {
                Id           = vm.Id,
                PlanName     = vm.PlanName,
                Description  = vm.Description,
                DurationDays = vm.DurationDays,
                Price        = vm.Price
            });

            if (!success)
            {
                ModelState.AddModelError("WrongData", error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Plan Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        // POST: /Plans/Activate/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Activate(int id)
        {
            var (success, error) = await _planService.ToggleActiveAsync(id);

            if (!success)
                TempData["ErrorMessage"] = error;
            else
                TempData["SuccessMessage"] = "Plan Status Updated";

            return RedirectToAction(nameof(Index));
        }
    }
}
