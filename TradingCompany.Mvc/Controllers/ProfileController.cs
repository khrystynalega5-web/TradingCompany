
using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Mvc.Models;
using Microsoft.Extensions.Localization;

namespace TradingCompany.Mvc.Controllers
{
    [Authorize(Roles = "User")]
    public class ProfileController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IWebHostEnvironment _environment;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public ProfileController(
            IUserService userService,
            IMapper mapper,
            IWebHostEnvironment environment,
            IStringLocalizer<SharedResource> localizer)
        {
            _userService = userService;
            _mapper = mapper;
            _environment = environment;
            _localizer = localizer;
        }
        // ПЕРЕГЛЯД ПРОФІЛЮ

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
        // РЕДАГУВАННЯ ПРОФІЛЮ

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(
            ProfileEditViewModel model)
        {
            // Перевіряємо правильність заповнених полів
            if (!ModelState.IsValid)
            {
                var user = await _userService.GetCurrentUserAsync();
                model.PhotoPath = user?.PhotoPath;

                return View(model);
            }

            try
            {
                // Отримуємо поточного користувача
                var currentUser =
                    await _userService.GetCurrentUserAsync();

                if (currentUser == null)
                {
                    return NotFound();
                }

                // Перетворюємо ViewModel на DTO
                var dto = _mapper.Map<UpdateProfileDto>(model);

                // Зберігаємо поточну фотографію
                dto.PhotoPath = currentUser.PhotoPath;

                // Оновлюємо дані через бізнес-логіку
                await _userService.UpdateProfileAsync(dto);

                TempData["SuccessMessage"] = _localizer["ProfileUpdated"].Value;

                return RedirectToAction(nameof(Index));
            }
            catch (ArgumentException ex)
            {
                // Помилки перевірки даних
                ModelState.AddModelError(
                    string.Empty,
                    ex.Message);

                var user = await _userService.GetCurrentUserAsync();
                model.PhotoPath = user?.PhotoPath;

                return View(model);
            }
            catch (UnauthorizedAccessException ex)
            {
                // Неправильний поточний пароль
                if (ex.Message.StartsWith(
                    "Неправильний поточний пароль",
                    StringComparison.OrdinalIgnoreCase))
                {
                    ModelState.AddModelError(
                        nameof(model.CurrentPassword),
                        "Неправильний поточний пароль.");

                    // Залишаємо фотографію у формі
                    var user =
                        await _userService.GetCurrentUserAsync();

                    model.PhotoPath = user?.PhotoPath;

                    // Повертаємо сторінку з помилкою
                    return View(model);
                }

                // Справжня помилка прав доступу
                return Forbid();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
        }
        // ЗАВАНТАЖЕННЯ ФОТОГРАФІЇ

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(6 * 1024 * 1024)]
        public async Task<IActionResult> UploadPhoto(
            IFormFile? photo)
        {
            const long maxSize = 5 * 1024 * 1024;

            // Перевіряємо наявність фотографії
            if (photo == null || photo.Length == 0)
            {
                TempData["PhotoError"] =
                    "Виберіть фотографію.";

                return RedirectToAction(nameof(Index));
            }

            // Перевіряємо розмір фотографії
            if (photo.Length > maxSize)
            {
                TempData["PhotoError"] =
                    "Розмір фотографії не повинен перевищувати 5 МБ.";

                return RedirectToAction(nameof(Index));
            }

            // Перевіряємо розширення файла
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

            // JPG
            bool isJpeg =
                header[0] == 0xFF &&
                header[1] == 0xD8 &&
                header[2] == 0xFF;

            // PNG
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

            // Папка для фотографій
            string folder = Path.Combine(
                _environment.WebRootPath,
                "uploads",
                "avatars");

            Directory.CreateDirectory(folder);

            // Генеруємо унікальне ім'я файла
            string safeExtension = isPng ? ".png" : ".jpg";

            string fileName =
                Guid.NewGuid().ToString("N") + safeExtension;

            string filePath = Path.Combine(folder, fileName);

            string photoPath =
                "/uploads/avatars/" + fileName;

            bool updated = false;

            try
            {
                // Зберігаємо фотографію на диск
                await using (var stream = new FileStream(
                    filePath,
                    FileMode.CreateNew,
                    FileAccess.Write))
                {
                    await photo.CopyToAsync(stream);
                }

                // Формуємо DTO з поточними даними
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

                // Зберігаємо шлях до фотографії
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
                // Видаляємо новий файл,
                // якщо зберегти зміни не вдалося
                if (!updated &&
                    System.IO.File.Exists(filePath))
                {
                    try
                    {
                        System.IO.File.Delete(filePath);
                    }
                    catch (IOException)
                    {
                        // Не приховуємо початкову помилку
                    }
                }
            }
        }
    }
}

