using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using RestaurantMVC.ViewModel.Auth;

namespace RestaurantMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory clientFactory)
        {
            _httpClient = clientFactory.CreateClient("TonksuApi");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginUser)
        {
            var response = await _httpClient.PostAsJsonAsync("auth/login", loginUser);
            if (!response.IsSuccessStatusCode)
            {
                return View(loginUser);
            }
            var tokenResponse = await response.Content.ReadFromJsonAsync<TokenResponse>();
            var jwt = tokenResponse.Token;

            var handler = new JwtSecurityTokenHandler();
            var jwtObject = handler.ReadJwtToken(jwt);

            var claims = jwtObject.Claims.ToList();

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, new AuthenticationProperties
            {
                IsPersistent = true,
                ExpiresUtc = jwtObject.ValidTo
            });

            HttpContext.Response.Cookies.Append("jwtToken", jwt, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Strict,
                Expires = jwtObject.ValidTo
            });

            return RedirectToAction("Index", "AdminBooking");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            HttpContext.Response.Cookies.Delete("jwtToken");

            return RedirectToAction("Index", "Home");
        }
    }
}