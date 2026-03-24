using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using FashionApp.Frontend.Repositories;
using FashionApp.Frontend.ViewModels.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace FashionApp.Frontend.Controllers
{
    public class AuthController : Controller
    {
        private readonly IAuthRepository _authRepository;

        public AuthController(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _authRepository.LoginAsync(model);
            if (result.Success)
            {
                // Giải mã Token để ghép vào Identity Cookie
                var handler = new JwtSecurityTokenHandler();
                var jwtSecurityToken = handler.ReadJwtToken(result.Token);
                var rawClaims = jwtSecurityToken.Claims.ToList();
                
                // Chuẩn hoá toàn bộ Role về chữ thường (lowercase) và ép đúng URI ClaimTypes
                var claims = rawClaims.Select(c => 
                {
                    if (c.Type == ClaimTypes.Role || c.Type == "role")
                        return new Claim(ClaimTypes.Role, c.Value.ToLower());
                        
                    if (c.Type == ClaimTypes.Name || c.Type == "name" || c.Type == "unique_name")
                        return new Claim(ClaimTypes.Name, c.Value);
                        
                    return c;
                }).ToList();
                
                var claimsIdentity = new ClaimsIdentity(
                    claims, 
                    CookieAuthenticationDefaults.AuthenticationScheme, 
                    ClaimTypes.Name, 
                    ClaimTypes.Role);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = model.RememberMe,
                    ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7)
                };

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme, 
                    new ClaimsPrincipal(claimsIdentity), 
                    authProperties);

                // Giữ lại Cookie Token thô để call API
                Response.Cookies.Append("jwt_token", result.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = false, // Set false for dev without https
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(7)
                });
                
                var userRole = claims.FirstOrDefault(c => c.Type == ClaimTypes.Role || c.Type == "role")?.Value;
                
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                if (userRole?.ToLower() == "admin")
                {
                    return Redirect("/Admin/Dashboard");
                }

                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }

        [HttpGet]
        public IActionResult Register() => View();

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _authRepository.RegisterAsync(model);
            if (result.Success)
            {
                return RedirectToAction("Login");
            }

            ModelState.AddModelError(string.Empty, result.Message);
            return View(model);
        }
        
        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            Response.Cookies.Delete("jwt_token");
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
