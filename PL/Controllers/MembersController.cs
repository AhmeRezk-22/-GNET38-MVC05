using BLL.DTOs;
using BLL.Services.Interfaces;
using DAL.Enums;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class MembersController : Controller
    {
        private readonly IMemberService     _memberService;
        private readonly IUnitOfWork        _uow;
        private readonly IWebHostEnvironment _env;

        public MembersController(IMemberService memberService,
                                  IUnitOfWork uow,
                                  IWebHostEnvironment env)
        {
            _memberService = memberService;
            _uow           = uow;
            _env           = env;
        }

        // GET: /Members
        public async Task<IActionResult> Index()
        {
            var members = await _memberService.GetAllAsync();
            var vms = members.Select(m => new MemberIndexViewModel
            {
                Id     = m.Id,
                Name   = m.Name,
                Email  = m.Email,
                Phone  = m.Phone,
                Gender = m.Gender.ToString(),
                Photo  = m.Photo
            });
            return View(vms);
        }

        // GET: /Members/Create
        public IActionResult Create()
        {
            return View(new CreateMemberViewModel
            {
                HealthRecordViewModel = new HealthRecordViewModel()
            });
        }

        // POST: /Members/Create
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _memberService.CreateAsync(new CreateMemberDto
            {
                Name           = vm.Name,
                Email          = vm.Email,
                Phone          = vm.Phone,
                DateOfBirth    = vm.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                Gender         = vm.Gender,
                BuildingNumber = vm.BuildingNumber.ToString(),
                Street         = vm.Street,
                City           = vm.City,
                Height         = (double)vm.HealthRecordViewModel.Height,
                Weight         = (double)vm.HealthRecordViewModel.Weight,
                BloodType      = Enum.TryParse<BloodType>(
                                     vm.HealthRecordViewModel.BloodType
                                       .Replace("+", "Pos").Replace("-", "Neg"),
                                     out var bt) ? bt : BloodType.OPos,
                Note           = vm.HealthRecordViewModel.Note
            }, _env.WebRootPath);

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Members/MemberDetails/5
        public async Task<IActionResult> MemberDetails(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m is null) return NotFound();

            // Get active membership if any
            var membership = await _uow.Memberships.Query()
                .Include(ms => ms.Plan)
                .Where(ms => ms.MemberId == id && ms.EndDate > DateTime.Now)
                .FirstOrDefaultAsync();

            return View(new MemberDetailsViewModel
            {
                Id                  = m.Id,
                Name                = m.Name,
                Email               = m.Email,
                Phone               = m.Phone,
                Gender              = m.Gender.ToString(),
                DateOfBirth         = DateOnly.FromDateTime(m.DateOfBirth),
                PlanName            = membership?.Plan?.Name,
                MembershipStartDate = membership?.StartDate.ToString("dd MMM yyyy"),
                MembershipEndDate   = membership?.EndDate.ToString("dd MMM yyyy"),
                Address             = $"{m.BuildingNumber}, {m.Street}, {m.City}",
                Photo               = m.Photo
            });
        }

        // GET: /Members/HealthRecordDetails/5
        public async Task<IActionResult> HealthRecordDetails(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m?.HealthRecord is null) return NotFound();

            var hr = m.HealthRecord;
            return View(new HealthRecordViewModel
            {
                Height    = (decimal)hr.Height,
                Weight    = (decimal)hr.Weight,
                BloodType = hr.BloodType.ToString().Replace("Pos", "+").Replace("Neg", "-"),
                Note      = hr.Note
            });
        }

        // GET: /Members/EditMember/5
        public async Task<IActionResult> EditMember(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m is null) return NotFound();

            return View(new MemberToUpdateViewModel
            {
                Name           = m.Name,
                Photo          = m.Photo,
                Email          = m.Email,
                Phone          = m.Phone,
                BuildingNumber = int.TryParse(m.BuildingNumber, out var bn) ? bn : 0,
                City           = m.City,
                Street         = m.Street
            });
        }

        // POST: /Members/EditMember
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMember(int id, MemberToUpdateViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var (success, error) = await _memberService.UpdateAsync(new UpdateMemberDto
            {
                Id             = id,
                Email          = vm.Email,
                Phone          = vm.Phone,
                BuildingNumber = vm.BuildingNumber.ToString(),
                Street         = vm.Street,
                City           = vm.City
            });

            if (!success)
            {
                ModelState.AddModelError(string.Empty, error!);
                return View(vm);
            }

            TempData["SuccessMessage"] = "Member Updated Successfully";
            return RedirectToAction(nameof(Index));
        }

        // GET: /Members/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var m = await _memberService.GetByIdAsync(id);
            if (m is null) return NotFound();

            ViewBag.MemberName = m.Name;
            ViewBag.MemberId   = id;
            return View();
        }

        // POST: /Members/DeleteConfirmed
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var (success, error) = await _memberService.DeleteAsync(id);

            if (!success)
            {
                TempData["ErrorMessage"] = error;
                return RedirectToAction(nameof(Delete), new { id });
            }

            TempData["SuccessMessage"] = "Member Deleted Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
