using System;
using SiteStorageAppV2.Infrastructure;
using SiteStorageAppV2.Models;
using SiteStorageAppV2.Services;

namespace SiteStorageAppV2.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly AuthService _authService = new AuthService();
        private readonly LogService _logService = new LogService();

        private string _login;
        private string _password;
        private string _status;

        public string Login
        {
            get { return _login; }
            set { _login = value; OnPropertyChanged(); }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; OnPropertyChanged(); }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; OnPropertyChanged(); }
        }

        public RelayCommand LoginCommand { get; private set; }
        public RelayCommand RegisterCommand { get; private set; }

        public Action<User> LoginSucceeded { get; set; }

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(_ => LoginExecute());
            RegisterCommand = new RelayCommand(_ => RegisterExecute());
        }

        private void LoginExecute()
        {
            var user = _authService.Login(Login, Password);

            if (user == null)
            {
                Status = "Неверный логин или пароль";
                return;
            }

            _logService.AddLog(user.Id, "Вход в систему");
            Status = "Успешный вход";

            if (LoginSucceeded != null)
                LoginSucceeded(user);
        }

        private void RegisterExecute()
        {
            var user = _authService.Register(Login, Password);

            if (user == null)
            {
                Status = "Не удалось зарегистрировать пользователя";
                return;
            }

            _logService.AddLog(user.Id, "Регистрация");
            Status = "Регистрация успешна. Теперь войдите.";
        }
    }
}