using TradingCompany.Dto;

namespace TradingCompany.Wpf.Services
{
    public interface IWindowNavigationService
    {
        void ShowMainWindow(UserDto user);

        void ShowLoginWindow();
    }
}
