using BLL.Services.Interfaces;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PL.ViewModels;

namespace PL.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IMemberService  _memberService;
        private readonly ITrainerService _trainerService;
        private readonly ISessionService _sessionService;
        private readonly IUnitOfWork     _uow;

        public HomeController(IMemberService memberService,
                              ITrainerService trainerService,
                              ISessionService sessionService,
                              IUnitOfWork uow)
        {
            _memberService  = memberService;
            _trainerService = trainerService;
            _sessionService = sessionService;
            _uow            = uow;
        }

        public async Task<IActionResult> Index()
        {
            var now      = DateTime.Now;
            var members  = await _memberService.GetAllAsync();
            var trainers = await _trainerService.GetAllAsync();
            var sessions = await _sessionService.GetAllAsync();

            var activeCount = await _uow.Memberships.Query()
                .Where(ms => ms.EndDate > now)
                .Select(ms => ms.MemberId)
                .Distinct()
                .CountAsync();

            var vm = new DashboardViewModel
            {
                TotalMembers      = members.Count(),
                ActiveMembers     = activeCount,
                TotalTrainers     = trainers.Count(),
                UpcomingSessions  = sessions.Count(s => s.StartDate > now),
                OngoingSessions   = sessions.Count(s => s.StartDate <= now && s.EndDate >= now),
                CompletedSessions = sessions.Count(s => s.EndDate < now)
            };

            return View(vm);
        }
    }
}
