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
            var items = await _pantry.GetPantryItemsByUserIdAsync(userId);
            
            var model = new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                ProfilePicture = user.ProfilePicture ?? "avatar1",

                FridgeItems = items.Where(i => i.Type == PantryItemType.Pantry).ToList(),
                PantryItems = items.Where(i => i.Type == PantryItemType.Fridge).ToList()
            };

            return View(model);
        }

        [HttpPost("Profile/Add")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(ProfileViewModel model)
        {
            var dto = model.NewItem;
            var userId = _userManager.GetUserId(User);
            
            TempData["ActiveTab"] = dto.Type.ToString();

            // check if the item is there
            var existingItem = await _pantry.GetPantryItemByNameAsync(dto.Name, userId);
            if (existingItem != null && existingItem.Type == dto.Type)
            {
                // Send info back to index
                var user = await _userManager.FindByIdAsync(userId);
                var items = await _pantry.GetPantryItemsByUserIdAsync(userId);
                model.FirstName = user.FirstName;
                model.LastName = user.LastName;
                model.ProfilePicture = user.ProfilePicture ?? "avatar1";
                model.PantryItems = items.ToList();
                model.ExistingItemId = existingItem.Id;
                model.ExistingItemName = existingItem.Name;
                model.ExistingItemUnit = existingItem.Unit;
                model.ExistingItemQuantity = existingItem.Quantity;

                model.QuantityToAdd = dto.Quantity;
                return View("Index", model);
            }
            
            //Add new item
            var newItem = new PantryItem
            {
                UserId = userId,
                Name = dto.Name,
                Quantity = dto.Quantity,
                Unit = dto.Unit,
                Type = dto.Type 
            };

            await _pantry.AddPantryItemAsync(newItem);
            TempData["Message"] = $"{dto.Quantity} {dto.Unit} of {dto.Name} has been added to your {dto.Type.ToString().ToLower()}!";
            TempData["MessageType"] = dto.Type.ToString();
            
            model.NewItem = new PantryItemDto();
            model.PantryItems = (await _pantry.GetPantryItemsByUserIdAsync(userId)).ToList();

            return RedirectToAction("Index");

        }
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmAdd(int itemId, double quantityToAdd)
        {
            var item = await _pantry.GetPantryItemByIdAsync(itemId); 
            
            if (item != null)
            {
                item.Quantity += quantityToAdd;
                await _pantry.UpdatePantryItemAsync(item);

                TempData["Message"] = $"{item.Name} has been updated with {quantityToAdd} {item.Unit}! Total now: {item.Quantity} {item.Unit}.";
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var userId = _userManager.GetUserId(User);
            await _pantry.DeletePantryItemAsync(id, userId);
            return RedirectToAction("Index");
        }
    }
}