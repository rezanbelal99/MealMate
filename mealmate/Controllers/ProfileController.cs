using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using mealmate.Data;
using mealmate.Models;
using mealmate.Services;

namespace mealmate.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly IPantryService _pantry;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(IPantryService pantry, UserManager<ApplicationUser> userManager)
        {
            _pantry = pantry;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);
            var items = await _pantry.GetForUserAsync(userId);

            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                PantryItems = items.ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(PantryItemDto dto)
        {
            var userId = _userManager.GetUserId(User);
            var item = new PantryItem
            {
                UserId = userId,
                Name = dto.Name,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
            };

            await _pantry.AddAsync(item);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            await _pantry.DeleteAsync(id, userId);
            return RedirectToAction("Index");
        }
    }
}