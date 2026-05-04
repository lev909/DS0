using DS0.Models;
using DS0.Repositories;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class CargoTypeEditViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly CargoTipe _cargoType;
        private readonly bool _isEditMode;

        private string _name;
        private string _description;
        private string _specialConditions;
        private string _errorMessage;
        private bool _hasError;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); ((RelayCommand)SaveCommand).RaiseCanExecuteChanged(); }
        }

        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        public string SpecialConditions
        {
            get => _specialConditions;
            set { _specialConditions = value; OnPropertyChanged(); }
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

        public CargoTypeEditViewModel(IUnitOfWork unitOfWork, CargoTipe cargoType = null)
        {
            _unitOfWork = unitOfWork;
            _cargoType = cargoType ?? new CargoTipe();
            _isEditMode = cargoType != null;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(() => DialogResultChanged?.Invoke(false));

            InitializeData();
        }

        private void InitializeData()
        {
            if (_isEditMode)
            {
                Name = _cargoType.Name;
                Description = _cargoType.Description;
                SpecialConditions = _cargoType.SpecialConditions;
            }
        }

        private bool CanSave()
        {
            ClearError();

            if (string.IsNullOrWhiteSpace(Name))
            {
                ShowError("Название типа груза обязательно!");
                return false;
            }

            return true;
        }

        private void Save()
        {
            if (!CanSave()) return;

            try
            {
                _cargoType.Name = Name;
                _cargoType.Description = Description;
                _cargoType.SpecialConditions = SpecialConditions;

                DialogResultChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        public CargoTipe GetCargoType() => _cargoType;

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