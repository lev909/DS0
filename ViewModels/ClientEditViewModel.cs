using DS0.Models;
using DS0.Repositories;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class ClientEditViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Client _client;
        private readonly bool _isEditMode;

        private string _login;
        private string _password;
        private string _name;
        private string _email;
        private string _phone;
        private string _address;
        private int? _discount;
        private int? _managerId;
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

        public string Address
        {
            get => _address;
            set { _address = value; OnPropertyChanged(); }
        }

        public int? Discount
        {
            get => _discount;
            set { _discount = value; OnPropertyChanged(); }
        }

        public int? ManagerId
        {
            get => _managerId;
            set { _managerId = value; OnPropertyChanged(); }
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

        public ClientEditViewModel(IUnitOfWork unitOfWork, Client client = null)
        {
            _unitOfWork = unitOfWork;
            _client = client ?? new Client();
            _isEditMode = client != null;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(() => DialogResultChanged?.Invoke(false));

            InitializeData();
        }

        private void InitializeData()
        {
            if (_isEditMode)
            {
                Login = _client.Login;
                Password = _client.Password;
                Name = _client.Name;
                Email = _client.Email;
                Phone = _client.Phone;
                Address = _client.Address;
                Discount = _client.Discount;
                ManagerId = _client.ManagerId;
            }
            else
            {
                Password = string.Empty;
            }
        }

        private bool CanSave()
        {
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
            if (!CanSave()) return;

            try
            {
                _client.Login = Login;
                _client.Password = Password;
                _client.Name = Name;
                _client.Email = Email;
                _client.Phone = Phone;
                _client.Address = Address;
                _client.Discount = Discount;
                _client.ManagerId = ManagerId;

                DialogResultChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        public Client GetClient() => _client;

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