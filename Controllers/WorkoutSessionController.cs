using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    public class WorkoutSessionController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public WorkoutSessionController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: WorkoutSession
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessions
                .Include(w => w.User)
                .AsQueryable();
            
            // If user is logged in, show only their sessions, otherwise show all
            if (userId != null)
            {
                query = query.Where(w => w.UserId == userId);
            }
            
            var applicationDbContext = query.OrderByDescending(w => w.StartDateTime);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: WorkoutSession/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessions
                .Include(w => w.User)
                .Include(w => w.WorkoutSessionDetails)
                    .ThenInclude(d => d.Exercise)
                .Where(m => m.Id == id);
            
            // If user is logged in, only show their sessions, otherwise show all
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSession = await query.FirstOrDefaultAsync();

            if (workoutSession == null)
            {
                return NotFound();
            }

            return View(workoutSession);
        }

        // GET: WorkoutSession/Create
        [Authorize(Policy = "AdminOnly")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: WorkoutSession/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([Bind("Id,StartDateTime,EndDateTime")] WorkoutSession workoutSession)
        {
            var userId = _userManager.GetUserId(User);
            workoutSession.UserId = userId; // Will be null if not logged in, which is fine

            // Ensure StartDateTime is set (default to now if not provided)
            if (workoutSession.StartDateTime == default(DateTime))
            {
                workoutSession.StartDateTime = DateTime.Now;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(workoutSession);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"An error occurred while saving: {ex.Message}");
                }
            }
            
            // If we get here, there were validation errors
            return View(workoutSession);
        }

        // GET: WorkoutSession/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessions.Where(m => m.Id == id);
            
            // If user is logged in, only allow editing their sessions
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSession = await query.FirstOrDefaultAsync();

            if (workoutSession == null)
            {
                return NotFound();
            }
            return View(workoutSession);
        }

        // POST: WorkoutSession/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StartDateTime,EndDateTime")] WorkoutSession workoutSession)
        {
            if (id != workoutSession.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            
            // If user is logged in, ensure they own this session
            var query = _context.WorkoutSessions.Where(m => m.Id == id);
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var existingSession = await query.FirstOrDefaultAsync();

            if (existingSession == null)
            {
                return NotFound();
            }

            workoutSession.UserId = userId ?? existingSession.UserId; // Preserve existing UserId if not logged in

            if (ModelState.IsValid)
            {
                try
                {
                    // Manually update properties instead of using Update() to avoid tracking conflicts
                    existingSession.StartDateTime = workoutSession.StartDateTime;
                    existingSession.EndDateTime = workoutSession.EndDateTime;
                    existingSession.UserId = workoutSession.UserId;
                    
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WorkoutSessionExists(workoutSession.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(workoutSession);
        }

        // GET: WorkoutSession/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessions
                .Include(w => w.User)
                .Where(m => m.Id == id);
            
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSession = await query.FirstOrDefaultAsync();

            if (workoutSession == null)
            {
                return NotFound();
            }

            return View(workoutSession);
        }

        // POST: WorkoutSession/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessions.Where(m => m.Id == id);
            
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSession = await query.FirstOrDefaultAsync();

            if (workoutSession != null)
            {
                _context.WorkoutSessions.Remove(workoutSession);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool WorkoutSessionExists(int id)
        {
            return _context.WorkoutSessions.Any(e => e.Id == id);
        }
    }
}

