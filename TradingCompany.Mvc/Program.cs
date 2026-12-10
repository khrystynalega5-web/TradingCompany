using TradingCompany.Mvc.Mapping;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TradingCompany.Bll.Services;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories;
using TradingCompany.DAL.Repositories.Interface;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Builder;

namespace TradingCompany.Mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC
            // Локалізація
            builder.Services.AddLocalization(options =>
            {
                options.ResourcesPath = "Resources";
            });

            // MVC з підтримкою перекладів
            builder.Services.AddControllersWithViews()
                .AddViewLocalization()
                .AddDataAnnotationsLocalization(options =>
                {
                    options.DataAnnotationLocalizerProvider =
                        (type, factory) =>
                            factory.Create(typeof(SharedResource));
                });

            // Підтримувані мови
            builder.Services.Configure<RequestLocalizationOptions>(options =>
            {
                var cultures = new[] { "uk-UA", "en-US" };

                options.SetDefaultCulture("uk-UA");

                options.AddSupportedCultures(cultures);
                options.AddSupportedUICultures(cultures);

                // Визначаємо мову за cookie
                options.RequestCultureProviders =
                    new List<IRequestCultureProvider>
                    {
            new CookieRequestCultureProvider()
                    };
            });

            // Доступ до поточного HTTP-запиту
            builder.Services.AddHttpContextAccessor();

            // Підключення до SQL Server
            builder.Services.AddDbContext<TradingCompanyDbContext>(
                options => options.UseSqlServer(
                    builder.Configuration.GetConnectionString(
                        "TradingCompany")));

            // Реєстрація репозиторію
            builder.Services.AddScoped<IUserRepository, UserRepository>();

            // Сесія окремо для кожного HTTP-запиту
            builder.Services.AddScoped<ICurrentUserSession>(provider =>
            {
                var session = new CurrentUserSession();

                var httpContext = provider
                    .GetRequiredService<IHttpContextAccessor>()
                    .HttpContext;

                var user = httpContext?.User;

                string? idClaim = user?
                    .FindFirst(ClaimTypes.NameIdentifier)?.Value;

                string? role = user?
                    .FindFirst(ClaimTypes.Role)?.Value;

                if (user?.Identity?.IsAuthenticated == true &&
                    int.TryParse(idClaim, out int userId) &&
                    userId > 0 &&
                    !string.IsNullOrWhiteSpace(role))
                {
                    session.SignIn(userId, role);
                }

                return session;
            });

            // Реєстрація бізнес-логіки
            builder.Services.AddScoped<IUserService, UserService>();

            // Автентифікація через Cookies
            builder.Services
                .AddAuthentication(
                    CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Account/Login";
                    options.AccessDeniedPath = "/Account/AccessDenied";
                    options.Cookie.HttpOnly = true;
                    options.Cookie.SecurePolicy =
                        CookieSecurePolicy.Always;
                    options.SlidingExpiration = true;
                });

            // Авторизація
            builder.Services.AddAuthorization();

            // Реєстрація AutoMapper
            builder.Services.AddAutoMapper(
                cfg => { },
                typeof(ProfileMapping));

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

        
            app.UseRequestLocalization();

            app.UseAuthentication();

            app.UseAuthorization();

            app.MapStaticAssets();

            // Маршрут за замовчуванням — сторінка входу
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}