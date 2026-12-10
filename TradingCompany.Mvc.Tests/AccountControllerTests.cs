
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


        [TearDown]
        public void TearDown()
        {
            _controller.Dispose();
        }


        // ВІДКРИТТЯ СТОРІНКИ ВХОДУ
      

        [Test]
        public void Login_Get_ReturnsView()
        {
            
            var result = _controller.Login();

            Assert.That(result, Is.TypeOf<ViewResult>());

            var view = (ViewResult)result;

            Assert.That(
                view.Model,
                Is.TypeOf<LoginViewModel>());
        }
        // ВІДКРИТТЯ СТОРІНКИ РЕЄСТРАЦІЇ

        [Test]
        public void Register_Get_ReturnsView()
        {
           
            var result = _controller.Register();

           
            Assert.That(result, Is.TypeOf<ViewResult>());

            var view = (ViewResult)result;

            Assert.That(
                view.Model,
                Is.TypeOf<RegisterViewModel>());
        }
        // НЕКОРЕКТНІ ДАНІ ДЛЯ ВХОДУ

        [Test]
        public async Task Login_Post_InvalidModel_ReturnsView()
        {
            var model = new LoginViewModel
            {
                Username = "",
                Password = ""
            };

            _controller.ModelState.AddModelError(
                "Username",
                "Введіть логін.");

            var result = await _controller.Login(model);

            
            Assert.That(result, Is.TypeOf<ViewResult>());

            
            _userServiceMock.Verify(
                s => s.AuthenticateAsync(
                    It.IsAny<string>(),
                    It.IsAny<string>()),
                Times.Never);
        }
        // НЕКОРЕКТНІ ДАНІ РЕЄСТРАЦІЇ

        [Test]
        public async Task Register_Post_InvalidModel_ReturnsView()
        {
        
            var model = new RegisterViewModel
            {
                Username = "",
                Password = ""
            };

            _controller.ModelState.AddModelError(
                "Username",
                "Введіть логін.");

         
            var result = await _controller.Register(model);

        
            Assert.That(result, Is.TypeOf<ViewResult>());

            _userServiceMock.Verify(
                s => s.RegisterAsync(
                    It.IsAny<RegisterUserDto>()),
                Times.Never);
        }
        // НЕПРАВИЛЬНИЙ ЛОГІН АБО ПАРОЛЬ

        [Test]
        public async Task Login_Post_WrongCredentials_ReturnsError()
        {
            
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

            
            var result = await _controller.Login(model);

            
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
