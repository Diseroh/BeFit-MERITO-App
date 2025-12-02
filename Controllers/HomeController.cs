using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BeFit.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public HomeController(ILogger<HomeController> logger, UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> LoginAsAdmin()
        {
            if (!User.Identity?.IsAuthenticated ?? true)
            {
                return RedirectToAction("Index", "Home");
            }

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Check if user is already an admin
            if (await _userManager.IsInRoleAsync(user, "Administrator"))
            {
                TempData["Message"] = "You are already an administrator!";
                return RedirectToAction("Index", "Home");
            }

            // Add user to Administrator role
            var result = await _userManager.AddToRoleAsync(user, "Administrator");
            if (result.Succeeded)
            {
                // Refresh the sign-in to update claims
                await _signInManager.RefreshSignInAsync(user);
                TempData["Message"] = "You are now logged in as Administrator!";
            }
            else
            {
                TempData["Error"] = "Failed to assign administrator role. Please try again.";
            }

            return RedirectToAction("Index", "Home");
        }
    }
}

