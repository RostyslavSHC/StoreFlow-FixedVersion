using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace StoreFlow.Client.Controllers
{
    [Authorize]
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpFactory;
        public AccountController(IHttpClientFactory httpFactory) => _httpFactory = httpFactory;

        // profile view model
        public record ProfileViewModel(string Email, string FirstName, string LastName, string? Phone, string? Address);

        // login form and return url
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null) { ViewData["ReturnUrl"] = returnUrl; return View(); }

        // login authentication
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
        {
            // 1. Security - Authenticate
            // ------------------------------
            // authenticate user against Authentication API
            var client = _httpFactory.CreateClient("IdentityApi");
            var response = await client.PostAsJsonAsync("api/auth/login", new { email, password });
            // check success
            if (!response.IsSuccessStatusCode)
            {
                // keep the return URL on login fail
                ViewData["ReturnUrl"] = returnUrl;
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View();
            }

            // 2. Security - Authenticated
            // ------------------------------
            // get JWT access token from API
            var json = await response.Content.ReadFromJsonAsync<JsonElement>();
            var accessToken = json.GetProperty("accessToken").GetString() ?? string.Empty;

            // create new token
            var jwt = new JwtSecurityTokenHandler().ReadJwtToken(accessToken);
            // build claims (uniqueness for user - name and email)
            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, email),
                new(ClaimTypes.Email, email),
                new("access_token", accessToken)
            };
            // add claims and roles
            foreach (var roleClaim in jwt.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role"))
                claims.Add(new Claim(ClaimTypes.Role, roleClaim.Value));
            claims.AddRange(jwt.Claims.Where(c => c.Type == "display_name"));
            var userId = jwt.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
            if (userId != null) claims.Add(new Claim(ClaimTypes.NameIdentifier, userId));

            // 3. Security - Get Auth Cookie
            // ------------------------------
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
                new AuthenticationProperties { ExpiresUtc = new DateTimeOffset(jwt.ValidTo, TimeSpan.Zero), AllowRefresh = false });

            // 4. Security - ReturnUrl
            // ------------------------------
            // go back to return url or fallback to home
            return !string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)
                    ? Redirect(returnUrl)
                    : RedirectToAction("Index", "Home");
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register() => View();

        // Register User
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(string email, string password)
        {
            var client = _httpFactory.CreateClient("IdentityApi");
            var response = await client.PostAsJsonAsync("api/auth/register", new { email, password });
            if (!response.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, $"Registration failed: {await response.Content.ReadAsStringAsync()}");
                return View();
            }
            return RedirectToAction(nameof(Login));
        }

        // Get user profile
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var client = _httpFactory.CreateClient("IdentityApi");
            var token = User.FindFirst("access_token")?.Value;
            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var profile = await client.GetFromJsonAsync<ProfileViewModel>("api/auth/profile");
            return View(profile ?? new ProfileViewModel(User.Identity?.Name ?? "", "", "", "", ""));
        }

        // Update user profile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel vm)
        {
            var client = _httpFactory.CreateClient("IdentityApi");
            var token = User.FindFirst("access_token")?.Value;
            if (!string.IsNullOrWhiteSpace(token))
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var resp = await client.PutAsJsonAsync("api/auth/profile", vm);
            if (!resp.IsSuccessStatusCode)
            {
                ModelState.AddModelError(string.Empty, "Could not update profile.");
                return View(vm);
            }
            TempData["Success"] = "Profile updated successfully.";
            return RedirectToAction(nameof(Profile));
        }

        // Logout
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(string? returnUrl = null)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl)) return LocalRedirect(returnUrl);
            return RedirectToAction(nameof(Login));
        }

        // Access Denied
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied() => View();
    }
}
