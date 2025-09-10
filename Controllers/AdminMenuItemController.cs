using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.MenuItems;

namespace RestaurantMVC.Controllers
{
    [Authorize]
    public class AdminMenuItemController : Controller
    {
        private readonly IMenuItemService _menuItemService;
        public AdminMenuItemController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var menuItem = await _menuItemService.GetAllMenuItemsAsync();
            return View(menuItem);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new CreateMenuItemVM());
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMenuItemVM model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var success = await _menuItemService.CreateMenuItemAsync(model);
            if (success)
            {
                TempData["SuccessMessage"] = "Menu Item created successfully";
                return RedirectToAction("Index", "AdminMenuItem");
            }
            ModelState.AddModelError("", "Failed to create menu item");
            return View(model);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var menuItem = await _menuItemService.GetMenuItemAsync(id);
            if (menuItem == null)
            {
                return NotFound();
            }
            var editModel = new EditMenuItemVM
            {
                Id = menuItem.Id,
                Name = menuItem.Name,
                Description = menuItem.Description,
                Price = menuItem.Price,
                Category = menuItem.Category,
                IsPopular = menuItem.IsPopular,
                ImageUrl = menuItem.ImageUrl
            };
            return View(editModel);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditMenuItemVM model)
        {
            if (!ModelState.IsValid)
                return View(model);
            var success = await _menuItemService.UpdateMenuItemAsync(id, model);
            if (success)
            {
                TempData["SuccessMessage"] = "Menu Item updated successfully";
                return RedirectToAction("Index", "AdminMenuItem");
            }
            ModelState.AddModelError("", "Failed to update menu item");
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _menuItemService.DeleteMenuItemAsync(id);
            if (success)
            {
                TempData["SuccessMessage"] = "Menu Item deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete menu item";
            }
            return RedirectToAction("Index", "AdminMenuItem");
        }

    }
}
