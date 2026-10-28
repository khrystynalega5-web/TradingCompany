
using System;
using System.Windows;
using System.Windows.Controls;
using TradingCompany.Wpf.ViewModels;

namespace TradingCompany.Wpf.Views
{
    public partial class ProfileView : UserControl
    {
        private ProfileViewModel? _viewModel;

        public ProfileView()
        {
            InitializeComponent();

            Loaded += ProfileView_Loaded;
            Unloaded += ProfileView_Unloaded;
            DataContextChanged += ProfileView_DataContextChanged;
        }

        private void ProfileView_Loaded(
            object sender,
            RoutedEventArgs e)
        {
            SetViewModel(DataContext as ProfileViewModel);
        }

        private void ProfileView_Unloaded(
            object sender,
            RoutedEventArgs e)
        {
            SetViewModel(null);

            CurrentPasswordBox.Clear();
            NewPasswordBox.Clear();
            NewRecoveryKeywordBox.Clear();
        }

        private void ProfileView_DataContextChanged(
            object sender,
            DependencyPropertyChangedEventArgs e)
        {
            if (IsLoaded)
            {
                SetViewModel(e.NewValue as ProfileViewModel);
            }
        }

        private void SetViewModel(ProfileViewModel? viewModel)
        {
            if (ReferenceEquals(_viewModel, viewModel))
            {
                return;
            }

            if (_viewModel != null)
            {
                _viewModel.SensitiveFieldsResetRequested -= ClearSensitiveFields;
            }

            _viewModel = viewModel;

            if (_viewModel != null)
            {
                _viewModel.SensitiveFieldsResetRequested += ClearSensitiveFields;
            }
        }

        private void CurrentPasswordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (DataContext is ProfileViewModel viewModel &&
                sender is PasswordBox passwordBox)
            {
                viewModel.CurrentPassword = passwordBox.Password;
            }
        }

        private void NewPasswordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (DataContext is ProfileViewModel viewModel &&
                sender is PasswordBox passwordBox)
            {
                viewModel.NewPassword = passwordBox.Password;
            }
        }

        private void NewRecoveryKeywordBox_PasswordChanged(
            object sender,
            RoutedEventArgs e)
        {
            if (DataContext is ProfileViewModel viewModel &&
                sender is PasswordBox passwordBox)
            {
                viewModel.NewRecoveryKeyword = passwordBox.Password;
            }
        }

        private void ClearSensitiveFields()
        {
            CurrentPasswordBox.Clear();
            NewPasswordBox.Clear();
            NewRecoveryKeywordBox.Clear();
        }
    }
}
