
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

        [Test]
        public async Task Profile_WithoutLogin_RedirectsToLogin()
        {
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

            // Пробуємо відкрити профіль без авторизації
            var response = await client.GetAsync("/Profile");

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
