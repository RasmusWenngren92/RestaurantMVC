using Microsoft.AspNetCore.Mvc;

namespace RestaurantMVC.Controllers
{
    public class AdminMenuItemController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
