using AssetManagementSystem.Shared.Dtos.Authentication;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace AssetManagementSystem.Web.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl = "https://localhost:5001/api/Auth"; // ✅ change to your API URL

        public AuthController(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        [HttpGet]
        public async Task<IActionResult> Register()
        {
            // Fetch roles from API
            var response = await _httpClient.GetAsync($"{_apiBaseUrl}/GetRoles");

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Roles = new List<dynamic>();
                ViewBag.Error = "Unable to fetch roles.";
                return View();
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var roles = JsonConvert.DeserializeObject<List<RoleDto>>(jsonData);
            ViewBag.Roles = roles;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(UserDto user)
        {
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiBaseUrl}/Register", content);
            var result = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "Registration Successful!";
                return RedirectToAction("Login");
            }

            ViewBag.Error = "Registration failed: " + result;
            return View(user);
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(UserLoginDto user)
        {
            var json = JsonConvert.SerializeObject(user);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync($"{_apiBaseUrl}/Login", content);
            var result = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Invalid username or password";
                return View(user);
            }

            var tokenResponse = JsonConvert.DeserializeObject<TokenRefreshDto>(result);
            if (tokenResponse != null && (tokenResponse.isSuccess ?? false))
            {
                HttpContext.Session.SetString("JwtToken", tokenResponse.Token);
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = tokenResponse?.message ?? "Login failed.";
            return View(user);
        }
    }

    public class RoleDto
    {
        public Guid Id { get; set; }
        public string RoleName { get; set; }
    }
}

