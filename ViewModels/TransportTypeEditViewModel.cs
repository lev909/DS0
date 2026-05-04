using DS0.Models;
using DS0.Repositories;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class TransportTypeEditViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly TransportTipe _transportType;
        private readonly bool _isEditMode;

        private string _model;
        private string _description;
        private int? _capacity;
        private string _errorMessage;
        private bool _hasError;

        public string Model
        {
            get => _model;
            set { _model = value; OnPropertyChanged(); ((RelayCommand)SaveCommand).RaiseCanExecuteChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public int? Capacity
        {
            get => _capacity;
            set { _capacity = value; OnPropertyChanged(); }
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

        public TransportTypeEditViewModel(IUnitOfWork unitOfWork, TransportTipe transportType = null)
        {
            _unitOfWork = unitOfWork;
            _transportType = transportType ?? new TransportTipe();
            _isEditMode = transportType != null;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(() => DialogResultChanged?.Invoke(false));

            InitializeData();
        }

        private void InitializeData()
        {
            if (_isEditMode)
            {
                Model = _transportType.Model;
                Description = _transportType.Description;
                Capacity = _transportType.Capacity;
            }
        }

        private bool CanSave()
        {
            ClearError();

            if (string.IsNullOrWhiteSpace(Model))
            {
                ShowError("Модель транспорта обязательна!");
                return false;
            }

            if (Capacity < 0)
            {
                ShowError("Вместимость не может быть отрицательной!");
                return false;
            }

            return true;
        }

        private void Save()
        {
            if (!CanSave()) return;

            try
            {
                _transportType.Model = Model;
                _transportType.Description = Description;
                _transportType.Capacity = Capacity;

                DialogResultChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        public TransportTipe GetTransportType() => _transportType;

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