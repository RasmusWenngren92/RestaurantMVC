using Microsoft.AspNetCore.Mvc;

namespace RestaurantMVC.Controllers
{
    public class MenuItemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
