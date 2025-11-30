using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class SessionExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SessionExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: SessionExercises
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Challenge();

            var list = await _context.SessionExercises
                .Include(s => s.TrainingSession)
                .Include(s => s.ExerciseType)
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.TrainingSession!.StartTime)
                .ToListAsync();

            return View(list);
        }

        // GET: SessionExercises/Create
        public IActionResult Create()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Challenge();

            // tylko sesje tego użytkownika
            var sessions = _context.TrainingSessions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.StartTime)
                .ToList();

            ViewData["TrainingSessionId"] = new SelectList(
                sessions,
                "Id",
                "StartTime"   // w razie czego można potem zmienić na ładniejszy opis
            );

            ViewData["ExerciseTypeId"] = new SelectList(
                _context.ExerciseTypes.OrderBy(e => e.Name).ToList(),
                "Id",
                "Name"
            );

            return View();
        }

        // POST: SessionExercises/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionExerciseCreateDto model)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Challenge();

            if (ModelState.IsValid)
            {
                var entity = new SessionExercise
                {
                    TrainingSessionId = model.TrainingSessionId,
                    ExerciseTypeId = model.ExerciseTypeId,
                    Weight = model.Weight,
                    Sets = model.Sets,
                    Reps = model.Reps,
                    UserId = userId
                };

                _context.Add(entity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // przy błędach walidacji musimy odtworzyć listy
            var sessions = _context.TrainingSessions
                .Where(t => t.UserId == userId)
                .OrderByDescending(t => t.StartTime)
                .ToList();

            ViewData["TrainingSessionId"] = new SelectList(
                sessions,
                "Id",
                "StartTime",
                model.TrainingSessionId
            );

            ViewData["ExerciseTypeId"] = new SelectList(
                _context.ExerciseTypes.OrderBy(e => e.Name).ToList(),
                "Id",
                "Name",
                model.ExerciseTypeId
            );

            return View(model);
        }

        // reszta akcji (Details/Edit/Delete) może pozostać jak wygenerował scaffolder;
        // ważne, że Index i Create są powiązane z użytkownikiem.
    }
}
