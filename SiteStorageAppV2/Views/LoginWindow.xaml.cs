using System.Windows;
using SiteStorageAppV2.ViewModels;

namespace SiteStorageAppV2.Views
{
    public partial class LoginWindow : Window
    {
        private readonly LoginViewModel _viewModel;

        public LoginWindow()
        {
            InitializeComponent();
            _viewModel = new LoginViewModel();
            _viewModel.LoginSucceeded = OnLoginSucceeded;
            DataContext = _viewModel;
        }

        private void PasswordBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            _viewModel.Password = PasswordBox.Password;
        }

        private void OnLoginSucceeded(Models.User user)
        {
            var window = new MainWindow(user);
            window.Show();
            Close();
        }
    }
}