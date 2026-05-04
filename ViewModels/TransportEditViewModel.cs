using DS0.Models;
using DS0.Repositories;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class TransportEditViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly int? _transportId;

        public event Action<bool?> DialogResultChanged;
        public event PropertyChangedEventHandler PropertyChanged;

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); Validate(); }
        }

        private int? _transportTipeId;
        public int? TransportTipeId
        {
            get => _transportTipeId;
            set { _transportTipeId = value; OnPropertyChanged(); Validate(); }
        }

        private string _isAviable;
        public string IsAviable
        {
            get => _isAviable;
            set { _isAviable = value; OnPropertyChanged(); }
        }

        private string _registrationNumber;
        public string RegistrationNumber
        {
            get => _registrationNumber;
            set { _registrationNumber = value; OnPropertyChanged(); Validate(); }
        }

        private string _errorMessage;
        public string ErrorMessage
        {
            get => _errorMessage;
            set { _errorMessage = value; OnPropertyChanged(); }
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TransportTipe> TransportTypes { get; } = new();
        public ObservableCollection<string> AvailabilityOptions { get; } = new() { "Да", "Нет" };

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public TransportEditViewModel(IUnitOfWork unitOfWork, Transport transport = null)
        {
            _unitOfWork = unitOfWork;

            SaveCommand = new RelayCommand(async () => await SaveAsync());
            CancelCommand = new RelayCommand(Cancel);

            if (transport != null)
            {
                _transportId = transport.Id;
                _name = transport.Name;
                _transportTipeId = transport.TransportTipeId;
                _isAviable = transport.IsAviable;
                _registrationNumber = transport.RegistrationNumber;
            }
            else
            {
                _transportId = null;
                _isAviable = "Да";
            }
        }

        public async Task InitializeAsync()
        {
            var types = await _unitOfWork.TransportTipes.GetAllAsync();
            TransportTypes.Clear();
            foreach (var t in types)
                TransportTypes.Add(t);
        }

        private async Task SaveAsync()
        {
            Validate();
            if (HasError)
                return;

            try
            {
                if (_transportId.HasValue)
                {
                    var entity = await _unitOfWork.Transports.GetByIdAsync(_transportId.Value);
                    if (entity == null)
                    {
                        ErrorMessage = "Транспорт не найден в базе данных.";
                        HasError = true;
                        return;
                    }

                    entity.Name = Name;
                    entity.TransportTipeId = TransportTipeId;
                    entity.IsAviable = IsAviable;
                    entity.RegistrationNumber = RegistrationNumber;
                }
                else
                {
                    var newTransport = new Transport
                    {
                        Name = Name,
                        TransportTipeId = TransportTipeId,
                        IsAviable = IsAviable,
                        RegistrationNumber = RegistrationNumber
                    };
                    await _unitOfWork.Transports.AddAsync(newTransport);
                }

                await _unitOfWork.SaveChangesAsync();
                DialogResultChanged?.Invoke(true);
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка сохранения: {ex.Message}";
                HasError = true;
            }
        }

        private void Cancel()
        {
            DialogResultChanged?.Invoke(false);
        }

        private void Validate()
        {
            if (string.IsNullOrWhiteSpace(Name))
            {
                ErrorMessage = "Название обязательно.";
                HasError = true;
                return;
            }
            if (string.IsNullOrWhiteSpace(RegistrationNumber))
            {
                ErrorMessage = "Регистрационный номер обязателен.";
                HasError = true;
                return;
            }
            ErrorMessage = null;
            HasError = false;
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}