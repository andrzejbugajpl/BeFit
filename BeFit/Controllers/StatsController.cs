using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BeFit.Data;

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

        // GET statystyki z ostatnich 4 tygodni
        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            // statystyki 4 tygodnie - 28 dni w tył
            DateTime fourWeeks = DateTime.Now.AddDays(-28);

            var stats = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .Where(e => e.Session.UserId == userId && e.Session.Start >= fourWeeks)
                .GroupBy(e => e.ExerciseType.Name)
                .Select(g => new BeFit.Models.StatsViewModel
                {
                    ExerciseTypeName = g.Key,
                    Count = g.Count(),
                    TotalReps = g.Sum(e => e.NumOfSeries * e.NumOfReps),
                    AvgWeight = g.Average(e => e.Weight),
                    MaxWeight = g.Max(e => e.Weight)
                })
                .ToListAsync();

            return View(stats);
        }
    }
}