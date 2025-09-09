using Microsoft.AspNetCore.Mvc;

namespace RestaurantMVC.Controllers
{
    public class AdminBookingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
