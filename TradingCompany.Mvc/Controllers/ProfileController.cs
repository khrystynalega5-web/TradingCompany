
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading.Tasks;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Mvc.Models;

namespace TradingCompany.Mvc.Controllers
{
    [Authorize(Roles = "User")]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;

        public ProfileController(
            IUserService userService,
            IMapper mapper,
            IWebHostEnvironment environment)
        {
            _userService = userService;
            _mapper = mapper;
            _environment = environment;
        }

        // =========================================
        // 1. ПЕРЕГЛЯД ПРОФІЛЮ
        // =========================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userService.GetCurrentUserAsync();

            if (user == null)
            {
                return NotFound();
            }

            var model = _mapper.Map<ProfileEditViewModel>(user);

            return View(model);
        }

        // =========================================
        // 2. РЕДАГУВАННЯ ПРОФІЛЮ
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            ProfileEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var currentUser =
                    await _userService.GetCurrentUserAsync();

                if (currentUser == null)
                {
                    return NotFound();
                }

                var dto = _mapper.Map<UpdateProfileDto>(model);

                // Зберігаємо поточну фотографію
                dto.PhotoPath = currentUser.PhotoPath;

                await _userService.UpdateProfileAsync(dto);

                TempData["SuccessMessage"] =
                    "Профіль успішно оновлено!";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(
                    string.Empty, ex.Message);

                return View(model);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }

        // =========================================
        // 3. ЗАВАНТАЖЕННЯ ФОТОГРАФІЇ
        // =========================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadPhoto(
            IFormFile? photo)
        {
            const long maxSize = 5 * 1024 * 1024;

            if (photo == null || photo.Length == 0)
            {
                TempData["PhotoError"] =
                    "Виберіть фотографію.";

                return RedirectToAction(nameof(Index));
            }

            if (photo.Length > maxSize)
            {
                TempData["PhotoError"] =
                    "Розмір фотографії не повинен перевищувати 5 МБ.";

                return RedirectToAction(nameof(Index));
            }

            // Перевіряємо розширення
            string extension = Path
                .GetExtension(photo.FileName)
                .ToLowerInvariant();

            if (extension != ".jpg" &&
                extension != ".jpeg" &&
                extension != ".png")
            {
                TempData["PhotoError"] =
                    "Дозволені лише JPG та PNG.";

                return RedirectToAction(nameof(Index));
            }

            // Перевіряємо сигнатуру файла
            byte[] header = new byte[8];

            try
            {
                await using var input = photo.OpenReadStream();
                await input.ReadExactlyAsync(header);
            }
            catch (EndOfStreamException)
            {
                TempData["PhotoError"] =
                    "Файл зображення пошкоджений.";

                return RedirectToAction(nameof(Index));
            }

            bool isJpeg =
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF;

            bool isPng =
                header[0] == 0x89 &&
                header[1] == 0x50 &&
                header[2] == 0x4E &&
                header[3] == 0x47 &&
                header[4] == 0x0D &&
                header[5] == 0x0A &&
                header[6] == 0x1A &&
                header[7] == 0x0A;

            bool matchesExtension =
                (isJpeg &&
                    (extension == ".jpg" ||
                     extension == ".jpeg")) ||
                (isPng && extension == ".png");

            if (!matchesExtension)
            {
                TempData["PhotoError"] =
                    "Файл не відповідає формату JPG або PNG.";

                return RedirectToAction(nameof(Index));
            }

            // Отримуємо поточного користувача
            var user = await _userService.GetCurrentUserAsync();

            if (user == null)
            {
                return NotFound();
            }

            // Створюємо папку за потреби
            string folder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "avatars");

            Directory.CreateDirectory(folder);

            // Створюємо унікальне ім'я файла
            string safeExtension = isPng ? ".png" : ".jpg";

            string fileName =
                Guid.NewGuid().ToString("N") + safeExtension;

            string filePath = Path.Combine(folder, fileName);

            string photoPath = "/uploads/avatars/" + fileName;

            bool updated = false;

            try
            {
                // Записуємо фотографію на диск
                await using (var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write))
                {
                    await photo.CopyToAsync(stream);
                }

                // Використовуємо готову бізнес-логіку
                var dto = new UpdateProfileDto
                {
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    Phone = user.Phone,
                    Address = user.Address,
                    Gender = user.Gender,
                    BankCardLastFour = user.BankCardLastFour,
                    PhotoPath = photoPath
                };

                await _userService.UpdateProfileAsync(dto);

                updated = true;

                TempData["PhotoSuccess"] =
                    "Фотографію успішно оновлено!";

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                TempData["PhotoError"] = ex.Message;
                return RedirectToAction(nameof(Index));
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
            catch (IOException)
            {
                TempData["PhotoError"] =
                    "Не вдалося зберегти фотографію.";

                return RedirectToAction(nameof(Index));
            }
            finally
            {
                // Якщо оновлення не вдалося,
                // видаляємо новий файл
                if (!updated && System.IO.File.Exists(filePath))
                {
                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch (IOException)
                    {
                        // Помилка очищення не приховує
                        // початкову помилку
                    }
                }
            }
        }
    }
}
