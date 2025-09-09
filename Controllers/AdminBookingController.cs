using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantMVC.Controllers
{
    [Authorize]
    public class AdminBookingController : Controller
    {
        private readonly HttpClient _httpClient;
        public AdminBookingController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("TonksuAPI");
        }
        [HttpGet]
        public async Task <IActionResult> Index()
        {
            try
            {
                var response = await _httpClient.GetAsync("Bookings");
            }
            return View();
        }
        public IActionResult Create()
        {
            return View();
        }
        public IActionResult Edit()
        {
            return View();
        }
    }
}
