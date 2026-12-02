
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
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
    public class ProfileControllerTests
    {
        private Mock<IUserService> _userServiceMock = null!;
        private Mock<IMapper> _mapperMock = null!;
        private Mock<IWebHostEnvironment> _environmentMock = null!;

        private ProfileController _controller = null!;

        [SetUp]
        public void Setup()
        {
            _userServiceMock = new Mock<IUserService>();
            _mapperMock = new Mock<IMapper>();
            _environmentMock = new Mock<IWebHostEnvironment>();

            _controller = new ProfileController(
                _userServiceMock.Object,
                _mapperMock.Object,
                _environmentMock.Object);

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

        // ТЕСТ 1. Користувач існує — відкривається профіль

        [Test]
        public async Task Index_Get_UserExists_ReturnsView()
        {
            // Arrange
            var user = new UserDto
            {
                Id = 1,
                Username = "testuser",
                FirstName = "Марина",
                LastName = "Тестова",
                Email = "test@example.com",
                Role = "User"
            };

            var model = new ProfileEditViewModel
            {
                FirstName = "Марина",
                LastName = "Тестова",
                Email = "test@example.com"
            };

            _userServiceMock
                .Setup(s => s.GetCurrentUserAsync())
                .ReturnsAsync(user);

            _mapperMock
                .Setup(m => m.Map<ProfileEditViewModel>(user))
                .Returns(model);

            // Act
            var result = await _controller.Index();

            // Assert
            Assert.That(result, Is.TypeOf<ViewResult>());

            var view = (ViewResult)result;

            Assert.That(view.Model, Is.SameAs(model));

            _userServiceMock.Verify(
                s => s.GetCurrentUserAsync(),
                Times.Once);
        }

        // ТЕСТ 2. Користувача немає — повертається 404

        [Test]
        public async Task Index_Get_UserNotFound_ReturnsNotFound()
        {
            // Arrange
            _userServiceMock
                .Setup(s => s.GetCurrentUserAsync())
                .ReturnsAsync((UserDto?)null);

            // Act
            var result = await _controller.Index();

            // Assert
            Assert.That(result, Is.TypeOf<NotFoundResult>());

            _mapperMock.Verify(
                m => m.Map<ProfileEditViewModel>(
                    It.IsAny<UserDto>()),
                Times.Never);
        }
    }
}
