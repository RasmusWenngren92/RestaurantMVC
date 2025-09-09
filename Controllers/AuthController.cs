using Microsoft.AspNetCore.Mvc;

namespace RestaurantMVC.Controllers
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
