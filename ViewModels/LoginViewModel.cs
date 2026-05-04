using DS0.Models;
using DS0.Repositories;
using DS0.Services;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWindowService _windowService;

        private string _login;
        private string _password;
        private string _errorMessage;
        private bool _isAuthenticating;

        public event Action PasswordClearRequested;

        public string Login
        {
            get => _login;
            set
            {
                _login = value;
                OnPropertyChanged();
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged();
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                _errorMessage = value;
                OnPropertyChanged();
            }
        }

        public bool IsAuthenticating
        {
            get => _isAuthenticating;
            set
            {
                _isAuthenticating = value;
                OnPropertyChanged();
                ((RelayCommand)LoginCommand).RaiseCanExecuteChanged();
            }
        }

        public ICommand LoginCommand { get; }

        public LoginViewModel(IUnitOfWork unitOfWork, IWindowService windowService)
        {
            _unitOfWork = unitOfWork;
            _windowService = windowService;
            LoginCommand = new RelayCommand(async () => await LoginAsync(), CanLogin);
        }

        private bool CanLogin()
        {
            return !IsAuthenticating &&
                   !string.IsNullOrWhiteSpace(Login) &&
                   !string.IsNullOrWhiteSpace(Password);
        }

        private async Task LoginAsync()
        {
            IsAuthenticating = true;
            ErrorMessage = string.Empty;

            try
            {
                var userSession = await AuthenticateUserAsync();

                if (userSession.IsAuthenticated)
                {
                    NavigateToRoleWindow(userSession);
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль!";
                    PasswordClearRequested?.Invoke();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка авторизации: {ex.Message}";
                PasswordClearRequested?.Invoke();
            }
            finally
            {
                IsAuthenticating = false;
            }
        }

        private async Task<UserSession> AuthenticateUserAsync()
        {
            var managers = await _unitOfWork.Managers.GetAllAsync();
            var manager = managers.FirstOrDefault(m =>
                m.Login.Equals(Login.Trim(), StringComparison.OrdinalIgnoreCase) &&
                m.Password == Password);

            if (manager != null)
            {
                return new UserSession
                {
                    Role = UserRole.Manager,
                    UserId = manager.Id,
                    Login = manager.Login
                };
            }

            var couriers = await _unitOfWork.Couriers.GetAllAsync();
            var courier = couriers.FirstOrDefault(c =>
                c.Login.Equals(Login.Trim(), StringComparison.OrdinalIgnoreCase) &&
                c.Password == Password);

            if (courier != null)
            {
                return new UserSession
                {
                    Role = UserRole.Courier,
                    UserId = courier.Id,
                    Login = courier.Login
                };
            }

            var clients = await _unitOfWork.Clients.GetAllAsync();
            var client = clients.FirstOrDefault(c =>
                c.Login.Equals(Login.Trim(), StringComparison.OrdinalIgnoreCase) &&
                c.Password == Password);

            if (client != null)
            {
                return new UserSession
                {
                    Role = UserRole.Client,
                    UserId = client.Id,
                    Login = client.Login
                };
            }

            return new UserSession { Role = UserRole.None };
        }

        private void NavigateToRoleWindow(UserSession session)
        {
            switch (session.Role)
            {
                case UserRole.Manager:
                    _windowService.ShowMainWindow(session);
                    break;
                case UserRole.Courier:
                    _windowService.ShowCourierWindow(session);
                    break;
                case UserRole.Client:
                    _windowService.ShowClientWindow(session);
                    break;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}