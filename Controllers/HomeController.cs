using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.Models;
using RestaurantMVC.Services.IServices;

namespace RestaurantMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMenuItemService _menuItemService;

        public HomeController(IMenuItemService menuItemService)
        {
            _menuItemService = menuItemService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "AdminBooking");
            }
            var allItems = await _menuItemService.GetAllMenuItemsAsync();
            var popularItems = allItems.Where(mi => mi.IsPopular).ToList();
            return View(popularItems);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Info()
        {
            return View();
        }
    }
}