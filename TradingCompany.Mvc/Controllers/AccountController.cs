
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Mvc.Models;

namespace TradingCompany.Mvc.Controllers
{
    public class AccountController : Controller
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        // ==========================================
        // 1. СТОРІНКА АВТОРИЗАЦІЇ (GET)
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("User"))
                {
                    return RedirectToAction("Index", "Profile");
                }

                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel());
        }

        // ==========================================
        // 2. АВТОРИЗАЦІЯ КОРИСТУВАЧА (POST)
        // ==========================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole("User"))
                {
                    return RedirectToAction("Index", "Profile");
                }

                return RedirectToAction("Index", "Home");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Перевіряємо логін та пароль через BLL
            var user = await _userService.AuthenticateAsync(
                model.Username,
                model.Password);

            if (user == null)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Невірний логін або пароль.");

                return View(model);
            }

            // Створюємо дані авторизованого користувача
            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    user.Username),

                new Claim(
                    ClaimTypes.Role,
                    user.Role)
            };

            var identity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var principal = new ClaimsPrincipal(identity);

            // Створюємо cookie авторизації
            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                principal);

            // Переходимо залежно від ролі користувача
            if (user.Role == "User")
            {
                return RedirectToAction("Index", "Profile");
            }

            return RedirectToAction("Index", "Home");
        }

        // ==========================================
        // 3. СТОРІНКА РЕЄСТРАЦІЇ (GET)
        // ==========================================

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        // ==========================================
        // 4. РЕЄСТРАЦІЯ КОРИСТУВАЧА (POST)
        // ==========================================

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Перетворюємо дані форми на DTO
            var newUser = new RegisterUserDto
            {
                Username = model.Username,
                Password = model.Password,
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                Address = model.Address,
                RecoveryKeyword = model.RecoveryKeyword
            };

            try
            {
                // Реєструємо користувача через BLL
                bool registered =
                    await _userService.RegisterAsync(newUser);

                if (!registered)
                {
                    ModelState.AddModelError(
                        nameof(model.Username),
                        "Користувач із таким логіном уже існує.");

                    return View(model);
                }

                TempData["SuccessMessage"] =
                    "Реєстрація успішна! Тепер увійдіть.";

                return RedirectToAction("Login");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                return View(model);
            }
        }

        // ==========================================
        // 5. ВИХІД ІЗ СИСТЕМИ (POST)
        // ==========================================

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Очищаємо поточну сесію
            _userService.Logout();

            // Видаляємо cookie авторизації
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login");
        }

        // ==========================================
        // 6. СТОРІНКА ВІДМОВИ В ДОСТУПІ
        // ==========================================

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
