using DS0.Models;
using DS0.Repositories;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class RateEditViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Rate _rate;
        private readonly bool _isEditMode;

        private string _name;
        private string _description;
        private int? _ratio;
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

        public int? Ratio
        {
            get => _ratio;
            set { _ratio = value; OnPropertyChanged(); ((RelayCommand)SaveCommand).RaiseCanExecuteChanged(); }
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

        public RateEditViewModel(IUnitOfWork unitOfWork, Rate rate = null)
        {
            _unitOfWork = unitOfWork;
            _rate = rate ?? new Rate();
            _isEditMode = rate != null;

            SaveCommand = new RelayCommand(Save, CanSave);
            CancelCommand = new RelayCommand(() => DialogResultChanged?.Invoke(false));

            InitializeData();
        }

        private void InitializeData()
        {
            if (_isEditMode)
            {
                Name = _rate.Name;
                Description = _rate.Description;
                Ratio = _rate.Ratio;
            }
            else
            {
                Ratio = 1;
            }
        }

        private bool CanSave()
        {
            ClearError();

            if (string.IsNullOrWhiteSpace(Name))
            {
                ShowError("Название тарифа обязательно!");
                return false;
            }

            if (Ratio == null || Ratio <= 0)
            {
                ShowError("Коэффициент должен быть больше 0!");
                return false;
            }

            return true;
        }

        private void Save()
        {
            if (!CanSave()) return;

            try
            {
                _rate.Name = Name;
                _rate.Description = Description;
                _rate.Ratio = Ratio;

                DialogResultChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        public Rate GetRate() => _rate;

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