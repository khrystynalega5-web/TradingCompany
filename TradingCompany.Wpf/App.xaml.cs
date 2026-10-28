
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Windows;
using TradingCompany.Bll.Services;
using TradingCompany.DAL.Models;
using TradingCompany.DAL.Repositories;
using TradingCompany.DAL.Repositories.Interface;
using TradingCompany.Dto;
using TradingCompany.Wpf.ViewModels;
using TradingCompany.Wpf.Views;
using TradingCompany.Wpf.Services;

namespace TradingCompany.Wpf
{
    public partial class App : Application
    {
        public static IServiceProvider ServiceProvider { get; private set; } = null!;

        public App()
        {
            var services = new ServiceCollection();

            ConfigureServices(services);

            ServiceProvider = services.BuildServiceProvider();
        }



        private void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<TradingCompanyDbContext>(
                options => options.UseSqlServer(
                    @"Server=(local);Database=TradingCompanyDB;Trusted_Connection=True;TrustServerCertificate=True;Encrypt=False;"),
                contextLifetime: ServiceLifetime.Transient,
                optionsLifetime: ServiceLifetime.Singleton
            );

            services.AddTransient<IUserRepository, UserRepository>();

            services.AddSingleton<ICurrentUserSession, CurrentUserSession>();

            services.AddTransient<IUserService, UserService>();

            services.AddTransient<IPhotoPickerService, PhotoPickerService>();


            services.AddTransient<LoginViewModel>();
            services.AddTransient<RegisterViewModel>();

            services.AddTransient<LoginWindow>();
            services.AddTransient<RegisterWindow>();
            services.AddTransient<MainWindow>();

            services.AddTransient<Func<LoginWindow>>(
                provider => () =>
                    provider.GetRequiredService<LoginWindow>());

            services.AddTransient<Func<RegisterWindow>>(
                provider => () =>
                    provider.GetRequiredService<RegisterWindow>());

            services.AddTransient<Func<MainWindow>>(
                provider => () =>
                    provider.GetRequiredService<MainWindow>());


            services.AddTransient<Func<UserDto, ProfileViewModel>>(
                provider => user =>
                    new ProfileViewModel(
                        user,
                        provider.GetRequiredService<IUserService>(),
                        provider.GetRequiredService<IPhotoPickerService>()));


            services.AddTransient<IUserRegistrationWindowService,
                UserRegistrationWindowService>();

            services.AddTransient<IWindowNavigationService,
                WindowNavigationService>();
        }


        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ShutdownMode = ShutdownMode.OnLastWindowClose;

            var loginWindow = ServiceProvider.GetRequiredService<LoginWindow>();

            MainWindow = loginWindow;

            loginWindow.Show();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }

            base.OnExit(e);
        }
    }
}
