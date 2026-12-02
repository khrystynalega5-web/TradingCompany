
using System;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Testing;
using NUnit.Framework;
using TradingCompany.Mvc;

namespace TradingCompany.Mvc.Tests
{
    [TestFixture]
    public class MvcIntegrationTests
    {
        // ============================================
        // ІНТЕГРАЦІЙНИЙ ТЕСТ
        // ============================================

        [Test]
        public async Task Profile_WithoutLogin_RedirectsToLogin()
        {
            // Arrange
            // Запускаємо MVC-застосунок на тестовому сервері
            using var factory =
                new WebApplicationFactory<Program>();

            // Створюємо HTTP-клієнт
            using var client = factory.CreateClient(
                new WebApplicationFactoryClientOptions
                {
                    AllowAutoRedirect = false,
                    BaseAddress = new Uri("https://localhost")
                });

            // Act
            // Пробуємо відкрити профіль без авторизації
            var response = await client.GetAsync("/Profile");

            // Assert
            // Очікуємо перенаправлення (HTTP 302)
            Assert.That(
                response.StatusCode,
                Is.EqualTo(HttpStatusCode.Redirect));

            // Перевіряємо, що перенаправлення
            // веде на сторінку входу
            string? redirectUrl =
                response.Headers.Location?.ToString();

            Assert.That(
                redirectUrl,
                Is.Not.Null.And.Contains("/Account/Login"));
        }
    }
}
