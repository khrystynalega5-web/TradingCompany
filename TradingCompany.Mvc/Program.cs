
using TradingCompany.Mvc.Mapping;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TradingCompany.Bll.Services;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories;
using TradingCompany.DAL.Repositories.Interface;

namespace TradingCompany.Mvc
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // MVC
            builder.Services.AddControllersWithViews();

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

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}
