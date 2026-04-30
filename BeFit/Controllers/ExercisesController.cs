using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BeFit.Models;
using BeFit.Data;

namespace BeFit.Controllers
{
    [Authorize]
    public class ExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET lista ćwiczeń tylko dla zalogowanego użytkownika
        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercises = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .Where(e => e.Session.UserId == userId)
                .ToListAsync();
            return View(exercises);
        }

        // GET szczegóły jednego ćwiczenia
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session.UserId == userId);

            if (exercise == null)
            {
                return NotFound();
            }

            return View(exercise);
        }

        // GET tworzenie nowego ćwiczenia
        public IActionResult Create()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name");
            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId), "Id", "Start");
            return View();
        }

        // POST zapis ćwiczenia
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Weight,NumOfSeries,NumOfReps,ExerciseTypeId,SessionId")] Exercise exercise)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // czy wybrana sesja należy do użytkownika
            bool ownsSession = await _context.Session
                .AnyAsync(s => s.Id == exercise.SessionId && s.UserId == userId);

            if (!ownsSession)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Add(exercise);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId), "Id", "Start", exercise.SessionId);
            return View(exercise);
        }

        // GET edycja
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session.UserId == userId);

            if (exercise == null)
            {
                return NotFound();
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId), "Id", "Start", exercise.SessionId);
            return View(exercise);
        }

        // POST zapis edycji
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Weight,NumOfSeries,NumOfReps,ExerciseTypeId,SessionId")] Exercise exercise)
        {
            if (id != exercise.Id)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // sprawdzamy czy ćwiczenie należy do użytkownika
            bool ownsExercise = await _context.Exercise
                .AnyAsync(e => e.Id == id && e.Session.UserId == userId);

            if (!ownsExercise)
            {
                return NotFound();
            }

            // sprawdzamy czy wybrana sesja należy do użytkownika
            bool ownsSession = await _context.Session
                .AnyAsync(s => s.Id == exercise.SessionId && s.UserId == userId);

            if (!ownsSession)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exercise);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExerciseExists(exercise.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["ExerciseTypeId"] = new SelectList(_context.ExercisType, "Id", "Name", exercise.ExerciseTypeId);
            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.UserId == userId), "Id", "Start", exercise.SessionId);
            return View(exercise);
        }

        // GET usuwanie ćwiczenia
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.ExerciseType)
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session.UserId == userId);

            if (exercise == null) return NotFound();

            return View(exercise);
        }

        // POST potwierdzenie usunięcia
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exercise = await _context.Exercise
                .Include(e => e.Session)
                .FirstOrDefaultAsync(e => e.Id == id && e.Session.UserId == userId);

            if (exercise != null)
            {
                _context.Exercise.Remove(exercise);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool ExerciseExists(int id)
        {
            return _context.Exercise.Any(e => e.Id == id);
        }
    }
}