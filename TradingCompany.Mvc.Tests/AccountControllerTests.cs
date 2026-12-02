
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using NUnit.Framework;
using TradingCompany.Bll.Services;
using TradingCompany.Dto;
using TradingCompany.Mvc.Controllers;
using TradingCompany.Mvc.Models;

namespace TradingCompany.Mvc.Tests
{
    [TestFixture]
    public class AccountControllerTests
    {
        private Mock<IUserService> _userServiceMock = null!;
        private AccountController _controller = null!;

        // ============================================
        // ПІДГОТОВКА ПЕРЕД КОЖНИМ ТЕСТОМ
        // ============================================

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();

            _controller = new AccountController(
                _userServiceMock.Object);

            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        // ============================================
        // ОЧИЩЕННЯ ПІСЛЯ КОЖНОГО ТЕСТУ
        // ============================================

        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }

        // ============================================
        // ТЕСТ 1. ВІДКРИТТЯ СТОРІНКИ ВХОДУ
        // ============================================

        [Test]
        public void Login_Get_ReturnsView()
        {
            // Act
            var result = _controller.Login();

            // Assert
            Assert.That(result, Is.TypeOf<ViewResult>());

            var view = (ViewResult)result;

            Assert.That(
                view.Model,
                Is.TypeOf<LoginViewModel>());
        }

        // ============================================
        // ТЕСТ 2. ВІДКРИТТЯ СТОРІНКИ РЕЄСТРАЦІЇ
        // ============================================

        [Test]
        public void Register_Get_ReturnsView()
        {
            // Act
            var result = _controller.Register();

            // Assert
            Assert.That(result, Is.TypeOf<ViewResult>());

            var view = (ViewResult)result;

            Assert.That(
                view.Model,
                Is.TypeOf<RegisterViewModel>());
        }

        // ============================================
        // ТЕСТ 3. НЕКОРЕКТНІ ДАНІ ДЛЯ ВХОДУ
        // ============================================

        [Test]
        public async Task Login_Post_InvalidModel_ReturnsView()
        {
            // Arrange
            var model = new LoginViewModel
            {
                Username = "",
                Password = ""
            };

            _controller.ModelState.AddModelError(
                "Username",
                "Введіть логін.");

            // Act
            var result = await _controller.Login(model);

            // Assert
            Assert.That(result, Is.TypeOf<ViewResult>());

            // Сервіс авторизації не повинен викликатися
            _userServiceMock.Verify(
                s => s.AuthenticateAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }

        // ============================================
        // ТЕСТ 4. НЕКОРЕКТНІ ДАНІ РЕЄСТРАЦІЇ
        // ============================================

        [Test]
        public async Task Register_Post_InvalidModel_ReturnsView()
        {
            // Arrange
            var model = new RegisterViewModel
            {
                Username = "",
                Password = ""
            };

            _controller.ModelState.AddModelError(
                "Username",
                "Введіть логін.");

            // Act
            var result = await _controller.Register(model);

            // Assert
            Assert.That(result, Is.TypeOf<ViewResult>());

            // Реєстрація не повинна виконуватися
            _userServiceMock.Verify(
                s => s.RegisterAsync(
                    It.IsAny<RegisterUserDto>()),
                Times.Never);
        }

        // ============================================
        // ТЕСТ 5. НЕПРАВИЛЬНИЙ ЛОГІН АБО ПАРОЛЬ
        // ============================================

        [Test]
        public async Task Login_Post_WrongCredentials_ReturnsError()
        {
            // Arrange
            var model = new LoginViewModel
            {
                Username = "wronguser",
                Password = "wrongpassword"
            };

            _userServiceMock
                .Setup(s => s.AuthenticateAsync(
                    model.Username,
                    model.Password))
                .ReturnsAsync((UserDto?)null);

            // Act
            var result = await _controller.Login(model);

            // Assert
            Assert.That(result, Is.TypeOf<ViewResult>());

            Assert.That(
                _controller.ModelState.IsValid,
                Is.False);

            _userServiceMock.Verify(
                s => s.AuthenticateAsync(
                    model.Username,
                    model.Password),
                Times.Once);
        }
    }
}
