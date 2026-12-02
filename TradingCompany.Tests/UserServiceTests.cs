
using Moq;
using NUnit.Framework;
using System;
using System.Threading.Tasks;
using TradingCompany.Bll.Security;
using TradingCompany.Bll.Services;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories.Interface;
using TradingCompany.Dto;

namespace TradingCompany.Tests
{
    [TestFixture]
    public class UserServiceTests
    {
        private Mock<IUserRepository> _userRepositoryMock = null!;
        private CurrentUserSession _session = null!;
        private UserService _userService = null!;

        [SetUp]
        public void Setup()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _session = new CurrentUserSession();

            _userService = new UserService(
                _userRepositoryMock.Object,
                _session);
        }

        private static User CreateTestUser()
        {
            return new User
            {
                Id = 1,
                Username = "testuser",
                PasswordHash = PasswordSecurity.Hash("Password123"),
                FirstName = "Олена",
                LastName = "Петренко",
                Email = "olena@gmail.com",
                Phone = "+380991234567",
                Address = "Львів",
                Gender = "Жіноча",
                RecoveryKeyword = PasswordSecurity.Hash("SecretWord"),
                Role = "User"
            };
        }

        private static RegisterUserDto CreateRegistrationDto()
        {
            return new RegisterUserDto
            {
                Username = "newuser",
                Password = "Password123",
                FirstName = "Марія",
                LastName = "Іваненко",
                Email = "maria@gmail.com",
                Phone = "+380671234567",
                RecoveryKeyword = "SecretWord"
            };
        }

        private static UpdateProfileDto CreateUpdateProfileDto()
        {
            return new UpdateProfileDto
            {
                FirstName = "Марія",
                LastName = "Петренко",
                Email = "maria@gmail.com",
                Phone = "+380671234567",
                Address = "Київ",
                Gender = "Жіноча",
                BankCardLastFour = "1234"
            };
        }

        [Test]
        public async Task AuthenticateAsync_ValidCredentials_ReturnsUser()
        {
            var user = CreateTestUser();

            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync("testuser"))
                .ReturnsAsync(user);

            var result = await _userService.AuthenticateAsync(
                "testuser", "Password123");

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Username, Is.EqualTo("testuser"));
            Assert.That(_session.IsAuthenticated, Is.True);
            Assert.That(_session.UserId, Is.EqualTo(1));
        }

        [Test]
        public async Task AuthenticateAsync_InvalidPassword_ReturnsNull()
        {
            var user = CreateTestUser();

            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync("testuser"))
                .ReturnsAsync(user);

            var result = await _userService.AuthenticateAsync(
                "testuser", "WrongPassword");

            Assert.That(result, Is.Null);
            Assert.That(_session.IsAuthenticated, Is.False);
        }

        [Test]
        public async Task AuthenticateAsync_UserNotFound_ReturnsNull()
        {
            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync("unknown"))
                .ReturnsAsync((User?)null);

            var result = await _userService.AuthenticateAsync(
                "unknown", "Password123");

            Assert.That(result, Is.Null);
            Assert.That(_session.IsAuthenticated, Is.False);
        }

        [Test]
        public async Task AuthenticateAsync_EmptyUsername_ReturnsNull()
        {
            var result = await _userService.AuthenticateAsync(
                "", "Password123");

            Assert.That(result, Is.Null);

            _userRepositoryMock.Verify(
                r => r.GetByUsernameAsync(It.IsAny<string>()),
                Times.Never);
        }

        [Test]
        public async Task RegisterAsync_ValidData_AddsUser()
        {
            var newUser = CreateRegistrationDto();

            User? savedUser = null;

            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync("newuser"))
                .ReturnsAsync((User?)null);

            _userRepositoryMock
                .Setup(r => r.AddAsync(It.IsAny<User>()))
                .Callback<User>(u => savedUser = u)
                .Returns(Task.CompletedTask);

            var result = await _userService.RegisterAsync(newUser);

            Assert.That(result, Is.True);
            Assert.That(savedUser, Is.Not.Null);
            Assert.That(savedUser!.Username, Is.EqualTo("newuser"));
            Assert.That(savedUser.Role, Is.EqualTo("User"));

            Assert.That(
                PasswordSecurity.Verify(
                    "Password123",
                    savedUser.PasswordHash),
                Is.True);

            Assert.That(
                PasswordSecurity.Verify(
                    "SecretWord",
                    savedUser.RecoveryKeyword),
                Is.True);

            _userRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<User>()),
                Times.Once);
        }

        [Test]
        public async Task RegisterAsync_ExistingUsername_ReturnsFalse()
        {
            var existingUser = CreateTestUser();
            var newUser = CreateRegistrationDto();

            newUser.Username = "testuser";

            _userRepositoryMock
                .Setup(r => r.GetByUsernameAsync("testuser"))
                .ReturnsAsync(existingUser);

            var result = await _userService.RegisterAsync(newUser);

            Assert.That(result, Is.False);

            _userRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<User>()),
                Times.Never);
        }

        [Test]
        public void RegisterAsync_InvalidEmail_ThrowsException()
        {
            var newUser = CreateRegistrationDto();

            newUser.Email = "invalid-email";

            Assert.ThrowsAsync<ArgumentException>(
                async () => await _userService.RegisterAsync(newUser));

            _userRepositoryMock.Verify(
                r => r.AddAsync(It.IsAny<User>()),
                Times.Never);
        }

        [Test]
        public async Task GetCurrentUserAsync_NotAuthenticated_ReturnsNull()
        {
            var result = await _userService.GetCurrentUserAsync();

            Assert.That(result, Is.Null);

            _userRepositoryMock.Verify(
                r => r.GetByIdAsync(It.IsAny<int>()),
                Times.Never);
        }

        [Test]
        public async Task GetCurrentUserAsync_Authenticated_ReturnsOwnProfile()
        {
            var user = CreateTestUser();

            _session.SignIn(1, "User");

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(user);

            var result = await _userService.GetCurrentUserAsync();

            Assert.That(result, Is.Not.Null);
            Assert.That(result!.Id, Is.EqualTo(1));
            Assert.That(result.Username, Is.EqualTo("testuser"));
            Assert.That(result.FirstName, Is.EqualTo("Олена"));
        }

        [Test]
        public async Task UpdateProfileAsync_ValidData_UpdatesUser()
        {
            var user = CreateTestUser();
            var profile = CreateUpdateProfileDto();

            _session.SignIn(1, "User");

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(user);

            _userRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            var result = await _userService.UpdateProfileAsync(profile);

            Assert.That(result.FirstName, Is.EqualTo("Марія"));
            Assert.That(result.Email, Is.EqualTo("maria@gmail.com"));
            Assert.That(result.Address, Is.EqualTo("Київ"));
            Assert.That(result.BankCardLastFour, Is.EqualTo("1234"));

            _userRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<User>()),
                Times.Once);

            _userRepositoryMock.Verify(
                r => r.GetByIdAsync(1),
                Times.Once);
        }

        [Test]
        public void UpdateProfileAsync_NotAuthenticated_ThrowsException()
        {
            var profile = CreateUpdateProfileDto();

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _userService.UpdateProfileAsync(profile)); 

            _userRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<User>()),
                Times.Never);
        }

        [Test]
        public void UpdateProfileAsync_InvalidRole_ThrowsException()
        {
            var profile = CreateUpdateProfileDto();

            _session.SignIn(1, "Guest");

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _userService.UpdateProfileAsync(profile));

            _userRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<User>()),
                Times.Never);
        }

        [Test]
        public async Task UpdateProfileAsync_NewPasswordAndKeyword_UpdatesHashes()
        {
            var user = CreateTestUser();
            var profile = CreateUpdateProfileDto();

            profile.CurrentPassword = "Password123";
            profile.NewPassword = "NewPassword456";
            profile.NewRecoveryKeyword = "NewSecretWord";

            _session.SignIn(1, "User");

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(user);

            _userRepositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<User>()))
                .Returns(Task.CompletedTask);

            await _userService.UpdateProfileAsync(profile);

            Assert.That(
                PasswordSecurity.Verify(
                    "NewPassword456",
                    user.PasswordHash),
                Is.True);

            Assert.That(
                PasswordSecurity.Verify(
                    "NewSecretWord",
                    user.RecoveryKeyword),
                Is.True);

            Assert.That(
                PasswordSecurity.Verify(
                    "Password123",
                    user.PasswordHash),
                Is.False);

            _userRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<User>()),
                Times.Once);
        }

        [Test]
        public void UpdateProfileAsync_WrongCurrentPassword_ThrowsException()
        {
            var user = CreateTestUser();
            var profile = CreateUpdateProfileDto();

            profile.CurrentPassword = "WrongPassword";
            profile.NewPassword = "NewPassword456";

            _session.SignIn(1, "User");

            _userRepositoryMock
                .Setup(r => r.GetByIdAsync(1))
                .ReturnsAsync(user);

            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _userService.UpdateProfileAsync(profile));

            _userRepositoryMock.Verify(
                r => r.UpdateAsync(It.IsAny<User>()),
                Times.Never);
        }

        [Test]
        public void Logout_AuthenticatedUser_ClearsSession()
        {
            _session.SignIn(1, "User");

            _userService.Logout();

            Assert.That(_session.IsAuthenticated, Is.False);
            Assert.That(_session.UserId, Is.Null);
            Assert.That(_session.Role, Is.Null);
        }
    }
}
