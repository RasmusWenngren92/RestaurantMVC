using Microsoft.AspNetCore.Mvc;

namespace RestaurantMVC.Controllers
{
    public class AdminTableController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
