using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: TrainingSessions
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Challenge(); // przekieruje do logowania

            var sessions = await _context.TrainingSessions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.StartTime)
                .ToListAsync();

            return View(sessions);
        }

        // GET: TrainingSessions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TrainingSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingSessionCreateDto model)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Challenge();

            if (ModelState.IsValid)
            {
                var session = new TrainingSession
                {
                    StartTime = model.StartTime,
                    EndTime = model.EndTime,
                    UserId = userId
                };

                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // reszta akcji (Details/Edit/Delete) może zostać wygenerowana przez scaffoldera,
        // ale dla prostoty zostawiamy je tak jak były – działają na TrainingSession
        // i używają Id do wyszukania rekordu.
    }
}
