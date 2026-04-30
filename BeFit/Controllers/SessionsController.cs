using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using BeFit.Models;
using BeFit.Data;


namespace BeFit.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET sesja użytkownika
        public async Task<IActionResult> Index()
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return View(await _context.Session
                .Where(s => s.UserId == userId)
                .ToListAsync());
        }

        // GET szczegóły sesji
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // GET tworzenie sesji
        public IActionResult Create()
        {
            return View();
        }

        // POST zapis utworzonej sesji
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Start,End")] Session session)
        {
            session.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (ModelState.IsValid)
            {
                _context.Add(session);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        // GET edycja sesji
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST zapis edytowanej sesji
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Start,End")] Session session)
        {
            if (id != session.Id) return NotFound();

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            // sprawdzenie czy sesja należy do użytkownika
            bool owns = await _context.Session
                .AnyAsync(s => s.Id == id && s.UserId == userId);

            if (!owns) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    session.UserId = userId;
                    _context.Update(session);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SessionExists(session.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(session);
        }

        // GET usuwanie sesji
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (session == null)
            {
                return NotFound();
            }

            return View(session);
        }

        // POST potwierdzenie usunięcia sesji
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            string userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var session = await _context.Session
                .FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId);

            if (session != null)
            {
                _context.Session.Remove(session);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool SessionExists(int id)
        {
            return _context.Session.Any(e => e.Id == id);
        }
    }
}