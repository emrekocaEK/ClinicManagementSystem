using ClinicManagement.DTOs;
using ClinicManagement.Services;
using ClinicManagement.ViewModels.Account;
using Microsoft.AspNetCore.Mvc;

using ClinicManagement.Utility;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ClinicManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserServices _userServices;

        public AccountController(UserServices userServices)
        {
            _userServices = userServices;
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            return RedirectToAction("Login");
        }

        // Login sayfaları

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel
            {
                ReturnUrl = returnUrl
            });
        }

        // LOGIN İŞLEMİ
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userServices.GetUserByEmailAsync(model.Email);

            if (user == null ||
                !HashUtility.checkPassword(user.Password, model.Password))
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Email veya şifre hatalı."
                );

                return View(model);
            }

            if (!user.IsActivate)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Hesabınız aktif değil."
                );

                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    $"{user.Name} {user.Surname}"
                ),

                new Claim(ClaimTypes.Email, user.Email),

                new Claim("RoleId", user.RoleId.ToString()),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme
            );

            var principal = new ClaimsPrincipal(identity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = model.RememberMe,
                AllowRefresh = true
            };

            if (model.RememberMe)
            {
                authProperties.ExpiresUtc =
                    DateTimeOffset.UtcNow.AddDays(14);
            }

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal,
                authProperties
            );

            if (!string.IsNullOrEmpty(model.ReturnUrl) &&
                Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // ViewModel -> DTO dönüşümü
            CreateUserDto newUser = new CreateUserDto
            {
                Name = model.Name,
                Surname = model.Surname,
                Email = model.Email,
                Password = model.Password,
                PhoneNumber = model.PhoneNumber
            };

            bool isCreated = await _userServices.CreateUserAsync(newUser);

            if (!isCreated)
            {
                ModelState.AddModelError(
                    nameof(model.Email),
                    "Bu email adresi zaten kayıtlı."
                );

                return View(model);
            }

            TempData["SuccessMessage"] = "Kaydınız başarıyla oluşturuldu.";

            return RedirectToAction("Login");
        }
    }
}
