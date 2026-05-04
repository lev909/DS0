using DS0.Models;
using DS0.Repositories;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class CourierEditViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Courier _courier;
        private readonly bool _isEditMode;

        private string _login;
        private string _password;
        private string _name;
        private string _email;
        private string _phone;
        private string _errorMessage;
        private bool _hasError;

        public string Login
        {
            get => _login;
            set { _login = value; OnPropertyChanged(); ((RelayCommand)SaveCommand).RaiseCanExecuteChanged(); }
        }

        public string Password
        {
            get => _password;
            set { _password = value; OnPropertyChanged(); ((RelayCommand)SaveCommand).RaiseCanExecuteChanged(); }
        }

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string Phone
        {
            get => _phone;
            set { _phone = value; OnPropertyChanged(); }
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; OnPropertyChanged(); }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public event Action<bool?> DialogResultChanged;

        public CourierEditViewModel(IUnitOfWork unitOfWork, Courier courier = null)
        {
            _unitOfWork = unitOfWork;
            _courier = courier ?? new Courier();
            _isEditMode = courier != null;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(() => DialogResultChanged?.Invoke(false));

            InitializeData();
        }

        private void InitializeData()
        {
            if (_isEditMode)
            {
                Login = _courier.Login;
                Password = _courier.Password;
                Name = _courier.Name;
                Email = _courier.Email;
                Phone = _courier.Phone;
            }
            else
            {
                Password = string.Empty;
            }
        }

        private bool CanSave()
        {
            ClearError();
            if (string.IsNullOrWhiteSpace(Login))
            {
                ShowError("Логин обязателен!");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                ShowError("Пароль обязателен!");
                return false;
            }

            ClearError();
            return true;
        }

        private void Save()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ShowError("Имя обязательно!");
                return;
            }
            if (!CanSave()) return;

            try
            {
                _courier.Login = Login;
                _courier.Password = Password;
                _courier.Name = Name;
                _courier.Email = Email;
                _courier.Phone = Phone;

                DialogResultChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        public Courier GetCourier() => _courier;

        private void ShowError(string message)
        {
            ErrorMessage = message;
            HasError = true;
        }

        private void ClearError()
        {
            ErrorMessage = string.Empty;
            HasError = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}