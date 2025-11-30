using System;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;
using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        // GET: /Stats
        public async Task<IActionResult> Index()
        {
            // Id aktualnie zalogowanego użytkownika
            var userId = GetCurrentUserId();
            if (userId == null)
            {
                // brak zalogowanego użytkownika -> przekierowanie do logowania
                return Challenge();
            }

            // Ostatnie 4 tygodnie
            var since = DateTime.Now.AddDays(-28);

            var stats = await _context.SessionExercises
                .Include(se => se.TrainingSession)
                .Include(se => se.ExerciseType)
                .Where(se =>
                    se.UserId == userId &&                 // tylko ćwiczenia tego użytkownika
                    se.TrainingSession != null &&
                    se.TrainingSession.StartTime >= since &&
                    se.ExerciseType != null)
                .GroupBy(se => se.ExerciseType!.Name)
                .Select(g => new ExerciseStatsViewModel
                {
                    ExerciseName = g.Key,
                    PerformedCount = g.Count(),
                    TotalReps = g.Sum(se => se.Sets * se.Reps),
                    AverageWeight = g.Average(se => se.Weight),
                    MaxWeight = g.Max(se => se.Weight)
                })
                .OrderBy(s => s.ExerciseName)
                .ToListAsync();

            return View(stats);
        }
    }
}
