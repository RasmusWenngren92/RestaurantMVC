using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.Services.IServices;
using RestaurantMVC.ViewModel.MenuItems;

namespace RestaurantMVC.Controllers
{
    public class MenuItemController : Controller
    {
        private readonly IMenuItemService _menuItemService;
        public MenuItemController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }
        public async Task<IActionResult> Index()
        {
            var categorizedMenu = await _menuItemService.GetMenuItemsByCategoryAsync();
            return View(categorizedMenu.FirstOrDefault() ?? new CategorisedMenuItemVM { MenuByCategory = new Dictionary<string, List<MenuItemVM>>() });
        }
    }
}
