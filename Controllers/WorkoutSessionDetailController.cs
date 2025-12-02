using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using BeFit.Data;
using BeFit.Models;

namespace BeFit.Controllers
{
    public class WorkoutSessionDetailController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<IdentityUser> _userManager;

        public WorkoutSessionDetailController(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: WorkoutSessionDetail
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessionDetails
                .Include(w => w.Exercise)
                .Include(w => w.WorkoutSession)
                .Include(w => w.User)
                .AsQueryable();
            
            // If user is logged in, show only their details, otherwise show all
            if (userId != null)
            {
                query = query.Where(w => w.UserId == userId);
            }
            
            var applicationDbContext = query.OrderByDescending(w => w.WorkoutSession != null ? w.WorkoutSession.StartDateTime : DateTime.MinValue);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: WorkoutSessionDetail/Details/5
        [Authorize]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessionDetails
                .Include(w => w.Exercise)
                .Include(w => w.WorkoutSession)
                .Include(w => w.User)
                .Where(m => m.Id == id);
            
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSessionDetail = await query.FirstOrDefaultAsync();

            if (workoutSessionDetail == null)
            {
                return NotFound();
            }

            return View(workoutSessionDetail);
        }

        // GET: WorkoutSessionDetail/Create
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create()
        {
            var userId = _userManager.GetUserId(User);
            ViewData["ExerciseId"] = new SelectList(_context.Exercises, "Id", "Name");
            
            var query = _context.WorkoutSessions.AsQueryable();
            if (userId != null)
            {
                query = query.Where(w => w.UserId == userId);
            }
            
            var workoutSessions = await query
                .OrderByDescending(w => w.StartDateTime)
                .ToListAsync();
            
            var sessionList = workoutSessions.Select(w => new {
                Id = w.Id,
                Display = $"{w.StartDateTime:yyyy-MM-dd HH:mm} (ID: {w.Id})"
            }).ToList();
            
            ViewData["WorkoutSessionId"] = new SelectList(sessionList, "Id", "Display");
            return View();
        }

        // POST: WorkoutSessionDetail/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Create([Bind("Id,WorkoutSessionId,ExerciseId,Weight,NumberOfSets,Repetitions")] WorkoutSessionDetail workoutSessionDetail)
        {
            var userId = _userManager.GetUserId(User);
            
            // Verify the workout session exists
            var workoutSession = await _context.WorkoutSessions
                .FirstOrDefaultAsync(w => w.Id == workoutSessionDetail.WorkoutSessionId);
            
            // If user is logged in, verify they own the session
            if (userId != null && workoutSession != null && workoutSession.UserId != userId)
            {
                ModelState.AddModelError("WorkoutSessionId", "Invalid workout session.");
            }
            else if (workoutSession == null)
            {
                ModelState.AddModelError("WorkoutSessionId", "Workout session not found.");
            }

            workoutSessionDetail.UserId = userId; // Will be null if not logged in, which is fine

            if (ModelState.IsValid)
            {
                _context.Add(workoutSessionDetail);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["ExerciseId"] = new SelectList(_context.Exercises, "Id", "Name", workoutSessionDetail.ExerciseId);
            
            var workoutSessions = await _context.WorkoutSessions
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.StartDateTime)
                .ToListAsync();
            
            var sessionList = workoutSessions.Select(w => new {
                Id = w.Id,
                Display = $"{w.StartDateTime:yyyy-MM-dd HH:mm} (ID: {w.Id})"
            }).ToList();
            
            ViewData["WorkoutSessionId"] = new SelectList(sessionList, "Id", "Display", workoutSessionDetail.WorkoutSessionId);
            return View(workoutSessionDetail);
        }

        // GET: WorkoutSessionDetail/Edit/5
        [Authorize]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var workoutSessionDetail = await _context.WorkoutSessionDetails
                .FirstOrDefaultAsync(m => m.Id == id && m.UserId == userId);

            if (workoutSessionDetail == null)
            {
                return NotFound();
            }
            ViewData["ExerciseId"] = new SelectList(_context.Exercises, "Id", "Name", workoutSessionDetail.ExerciseId);
            
            var workoutSessions = await _context.WorkoutSessions
                .Where(w => w.UserId == userId)
                .OrderByDescending(w => w.StartDateTime)
                .ToListAsync();
            
            var sessionList = workoutSessions.Select(w => new {
                Id = w.Id,
                Display = $"{w.StartDateTime:yyyy-MM-dd HH:mm} (ID: {w.Id})"
            }).ToList();
            
            ViewData["WorkoutSessionId"] = new SelectList(sessionList, "Id", "Display", workoutSessionDetail.WorkoutSessionId);
            return View(workoutSessionDetail);
        }

        // POST: WorkoutSessionDetail/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Edit(int id, [Bind("Id,WorkoutSessionId,ExerciseId,Weight,NumberOfSets,Repetitions")] WorkoutSessionDetail workoutSessionDetail)
        {
            if (id != workoutSessionDetail.Id)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            
            // Verify the workout session exists
            var workoutSession = await _context.WorkoutSessions
                .FirstOrDefaultAsync(w => w.Id == workoutSessionDetail.WorkoutSessionId);
            
            // If user is logged in, verify they own the session
            if (userId != null && workoutSession != null && workoutSession.UserId != userId)
            {
                ModelState.AddModelError("WorkoutSessionId", "Invalid workout session.");
            }
            else if (workoutSession == null)
            {
                ModelState.AddModelError("WorkoutSessionId", "Workout session not found.");
            }

            // Ensure the detail record exists
            var detailQuery = _context.WorkoutSessionDetails.Where(m => m.Id == id);
            if (userId != null)
            {
                detailQuery = detailQuery.Where(m => m.UserId == userId);
            }
            
            var existingDetail = await detailQuery.FirstOrDefaultAsync();

            if (existingDetail == null)
            {
                return NotFound();
            }

            workoutSessionDetail.UserId = userId ?? existingDetail.UserId; // Preserve existing UserId if not logged in

            if (ModelState.IsValid)
            {
                try
                {
                    // Manually update properties instead of using Update() to avoid tracking conflicts
                    existingDetail.WorkoutSessionId = workoutSessionDetail.WorkoutSessionId;
                    existingDetail.ExerciseId = workoutSessionDetail.ExerciseId;
                    existingDetail.Weight = workoutSessionDetail.Weight;
                    existingDetail.NumberOfSets = workoutSessionDetail.NumberOfSets;
                    existingDetail.Repetitions = workoutSessionDetail.Repetitions;
                    existingDetail.UserId = workoutSessionDetail.UserId;
                    
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!WorkoutSessionDetailExists(workoutSessionDetail.Id))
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
            ViewData["ExerciseId"] = new SelectList(_context.Exercises, "Id", "Name", workoutSessionDetail.ExerciseId);
            
            var sessionQuery = _context.WorkoutSessions.AsQueryable();
            if (userId != null)
            {
                sessionQuery = sessionQuery.Where(w => w.UserId == userId);
            }
            
            var workoutSessions = await sessionQuery
                .OrderByDescending(w => w.StartDateTime)
                .ToListAsync();
            
            var sessionList = workoutSessions.Select(w => new {
                Id = w.Id,
                Display = $"{w.StartDateTime:yyyy-MM-dd HH:mm} (ID: {w.Id})"
            }).ToList();
            
            ViewData["WorkoutSessionId"] = new SelectList(sessionList, "Id", "Display", workoutSessionDetail.WorkoutSessionId);
            return View(workoutSessionDetail);
        }

        // GET: WorkoutSessionDetail/Delete/5
        [Authorize]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessionDetails
                .Include(w => w.Exercise)
                .Include(w => w.WorkoutSession)
                .Include(w => w.User)
                .Where(m => m.Id == id);
            
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSessionDetail = await query.FirstOrDefaultAsync();

            if (workoutSessionDetail == null)
            {
                return NotFound();
            }

            return View(workoutSessionDetail);
        }

        // POST: WorkoutSessionDetail/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = _userManager.GetUserId(User);
            var query = _context.WorkoutSessionDetails.Where(m => m.Id == id);
            
            if (userId != null)
            {
                query = query.Where(m => m.UserId == userId);
            }
            
            var workoutSessionDetail = await query.FirstOrDefaultAsync();

            if (workoutSessionDetail != null)
            {
                _context.WorkoutSessionDetails.Remove(workoutSessionDetail);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool WorkoutSessionDetailExists(int id)
        {
            return _context.WorkoutSessionDetails.Any(e => e.Id == id);
        }
    }
}

