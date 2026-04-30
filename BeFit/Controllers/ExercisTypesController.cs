using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    public class ExercisTypesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ExercisTypesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET typ ćwiczeń dla wszystkich
        public async Task<IActionResult> Index()
        {
            return View(await _context.ExercisType.ToListAsync());
        }

        // GET szczegóły ćwiczeń dla wszystkich
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercisType = await _context.ExercisType
                .FirstOrDefaultAsync(m => m.Id == id);

            if (exercisType == null)
            {
                return NotFound();
            }

            return View(exercisType);
        }

        // GET tworzenie rodzaju ćwiczeń ADMINISTRATOR
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST zapis rodzaju ćwiczeń ADMINISTRATOR
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("Id,Name")] ExercisType exercisType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(exercisType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(exercisType);
        }

        // GET edycja rodzaju ćwiczeń ADMINISTRATOR
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercisType = await _context.ExercisType.FindAsync(id);
            if (exercisType == null)
            {
                return NotFound();
            }

            return View(exercisType);
        }

        // POST zapis edycja rodzaju ćwiczeń ADMINISTRATOR
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name")] ExercisType exercisType)
        {
            if (id != exercisType.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(exercisType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ExercisTypeExists(exercisType.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(exercisType);
        }

        // GET usuwanie rodzaju ćwiczeń ADMINISTRATOR
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var exercisType = await _context.ExercisType
                .FirstOrDefaultAsync(m => m.Id == id);

            if (exercisType == null)
            {
                return NotFound();
            }

            return View(exercisType);
        }

        // POST potwierdzenie usunięcia ćwiczeń ADMINISTRATOR
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var exercisType = await _context.ExercisType.FindAsync(id);
            if (exercisType != null)
            {
                _context.ExercisType.Remove(exercisType);
            }
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ExercisTypeExists(int id)
        {
            return _context.ExercisType.Any(e => e.Id == id);
        }
    }
}