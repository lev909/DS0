using DS0.Models;
using DS0.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class ClientViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserSession _userSession;
        private string _welcomeMessage;
        private ObservableCollection<Order> _clientOrders;
        private Order _selectedOrder;
        private bool _showOrderDetails;

        private string _addressFrom;
        private string _addressTo;
        private string _selectedDeliveryType;
        private Rate _selectedRate;
        private string _errorMessage;
        private bool _hasError;
        private bool _isProcessing;
        private int? _totalCost;

        private ObservableCollection<CargoItem> _cargoItems;

        public ObservableCollection<Order> ClientOrders
        {
            get => _clientOrders;
            set
            {
                _clientOrders = value;
                OnPropertyChanged();
            }
        }

        public Order SelectedOrder
        {
            get => _selectedOrder;
            set
            {
                _selectedOrder = value;
                OnPropertyChanged();
                ShowOrderDetails = value != null;
                LoadOrderDetails();
            }
        }

        public bool ShowOrderDetails
        {
            get => _showOrderDetails;
            set
            {
                _showOrderDetails = value;
                OnPropertyChanged();
            }
        }
        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set
            {
                _welcomeMessage = value;
                OnPropertyChanged();
            }
        }

        public string AddressFrom
        {
            get => _addressFrom;
            set
            {
                _addressFrom = value;
                OnPropertyChanged();
                ClearError();
                CalculateTotalCost();
                ((RelayCommand)CreateOrderCommand).RaiseCanExecuteChanged();
            }
        }

        public string AddressTo
        {
            get => _addressTo;
            set
            {
                _addressTo = value;
                OnPropertyChanged();
                ClearError();
                CalculateTotalCost();
                ((RelayCommand)CreateOrderCommand).RaiseCanExecuteChanged();
            }
        }

        public string SelectedDeliveryType
        {
            get => _selectedDeliveryType;
            set
            {
                _selectedDeliveryType = value;
                OnPropertyChanged();
                CalculateTotalCost();
            }
        }

        public Rate SelectedRate
        {
            get => _selectedRate;
            set
            {
                _selectedRate = value;
                OnPropertyChanged();
                CalculateTotalCost();
            }
        }

        public int? TotalCost
        {
            get => _totalCost;
            set
            {
                _totalCost = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<CargoItem> CargoItems
        {
            get => _cargoItems;
            set
            {
                _cargoItems = value;
                OnPropertyChanged();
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

        public bool HasError
        {
            get => _hasError;
            set
            {
                _hasError = value;
                OnPropertyChanged();
            }
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                _isProcessing = value;
                OnPropertyChanged();
                ((RelayCommand)CreateOrderCommand).RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<string> DeliveryTypes { get; set; }
        public ObservableCollection<Rate> Rates { get; set; }

        public ICommand CreateOrderCommand { get; }
        public ICommand LoadDataCommand { get; }
        public ICommand AddCargoCommand { get; }
        public ICommand RemoveCargoCommand { get; }
        public ICommand LoadClientOrdersCommand { get; }
        public ICommand ViewOrderDetailsCommand { get; }
        public class CargoItem : INotifyPropertyChanged
        {
            private readonly ClientViewModel _parent;
            private int? _weight;
            private int? _volume;
            private string _description;
            private CargoTipe _selectedCargoType;
            private ObservableCollection<CargoTipe> _cargoTypes;

            public CargoItem(ClientViewModel parent)
            {
                _parent = parent;
            }

            public int? Weight
            {
                get => _weight;
                set
                {
                    _weight = value;
                    OnPropertyChanged();
                    _parent?.CalculateTotalCost();
                    _parent?.ClearError();
                    ((RelayCommand)_parent?.CreateOrderCommand)?.RaiseCanExecuteChanged();
                }
            }

            public int? Volume
            {
                get => _volume;
                set
                {
                    _volume = value;
                    OnPropertyChanged();
                    _parent?.CalculateTotalCost();
                    _parent?.ClearError();
                    ((RelayCommand)_parent?.CreateOrderCommand)?.RaiseCanExecuteChanged();
                }
            }

            public string Description
            {
                get => _description;
                set
                {
                    _description = value;
                    OnPropertyChanged();
                }
            }

            public CargoTipe SelectedCargoType
            {
                get => _selectedCargoType;
                set
                {
                    _selectedCargoType = value;
                    OnPropertyChanged();
                    _parent?.ClearError();
                    ((RelayCommand)_parent?.CreateOrderCommand)?.RaiseCanExecuteChanged();
                }
            }

            public ObservableCollection<CargoTipe> CargoTypes
            {
                get => _cargoTypes;
                set
                {
                    _cargoTypes = value;
                    OnPropertyChanged();
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged([CallerMemberName] string name = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }

        public ClientViewModel() : this(null, null) { }

        public ClientViewModel(IUnitOfWork unitOfWork, UserSession userSession)
        {
            _unitOfWork = unitOfWork ?? new UnitOfWork();
            _userSession = userSession;

            LoadClientOrdersCommand = new RelayCommand(LoadClientOrders);
            ViewOrderDetailsCommand = new RelayCommand<object>(param =>
            {
                if (param is Order order)
                    SelectedOrder = order;
            });

            WelcomeMessage = userSession != null
                ? $"Личный кабинет клиента: {userSession.Login}"
                : "Личный кабинет клиента";

            DeliveryTypes = new ObservableCollection<string>
            {
                "Стандартная",
                "Экспресс",
                "Экономичная"
            };

            Rates = new ObservableCollection<Rate>();
            CargoItems = new ObservableCollection<CargoItem>();

            CreateOrderCommand = new RelayCommand(CreateOrder, CanCreateOrder);
            LoadDataCommand = new RelayCommand(LoadData);
            AddCargoCommand = new RelayCommand(AddCargo);
            RemoveCargoCommand = new RelayCommand<object>(param =>
            {
                if (param is CargoItem item)
                    RemoveCargo(item);
            });

            SelectedDeliveryType = "Стандартная";

            LoadData();

            LoadClientOrders();
        }
        private async void LoadClientOrders()
        {
            try
            {
                if (_userSession?.UserId != null)
                {
                    var allOrders = await _unitOfWork.Orders.GetAllAsync();
                    var clientOrders = allOrders.Where(o => o.ClientId == _userSession.UserId)
                                               .OrderByDescending(o => o.Date)
                                               .ToList();

                    ClientOrders = new ObservableCollection<Order>(clientOrders);
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки заказов: {ex.Message}";
                HasError = true;
            }
        }

        private async void LoadOrderDetails()
        {
            if (SelectedOrder == null) return;

            try
            {
                if (SelectedOrder.RateId != null)
                    SelectedOrder.Rate = await _unitOfWork.Rates.GetByIdAsync(SelectedOrder.RateId.Value);

                var allCargos = await _unitOfWork.Cargos.GetAllAsync();
                SelectedOrder.Cargos = new List<Cargo>(allCargos.Where(c => c.OrderId == SelectedOrder.Id));

                OnPropertyChanged(nameof(SelectedOrder));
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки деталей: {ex.Message}";
                HasError = true;
            }
        }
        private async void LoadData()
        {
            try
            {
                var rates = await _unitOfWork.Rates.GetAllAsync();

                Rates.Clear();
                foreach (var rate in rates)
                    Rates.Add(rate);

                if (Rates.Count > 0)
                    SelectedRate = Rates[0];

                var cargoTypes = await _unitOfWork.CargoTipes.GetAllAsync();

                AddCargoWithTypes(cargoTypes);

                CalculateTotalCost();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка загрузки данных: {ex.Message}";
                HasError = true;
            }
        }

        private void AddCargoWithTypes(IEnumerable<CargoTipe> cargoTypes)
        {
            var newCargo = new CargoItem(this);
            newCargo.CargoTypes = new ObservableCollection<CargoTipe>(cargoTypes);
            if (cargoTypes.Any())
                newCargo.SelectedCargoType = cargoTypes.First();

            CargoItems.Add(newCargo);
            CalculateTotalCost();
            ((RelayCommand)CreateOrderCommand).RaiseCanExecuteChanged();
        }

        private void AddCargo()
        {
            Task.Run(async () =>
            {
                var cargoTypes = await _unitOfWork.CargoTipes.GetAllAsync();
                App.Current.Dispatcher.Invoke(() =>
                {
                    AddCargoWithTypes(cargoTypes);
                });
            });
        }

        private void RemoveCargo(CargoItem item)
        {
            if (CargoItems.Count > 1)
            {
                CargoItems.Remove(item);
                CalculateTotalCost();
                ((RelayCommand)CreateOrderCommand).RaiseCanExecuteChanged();
            }
            else
            {
                ErrorMessage = "Должен быть хотя бы один груз";
                HasError = true;
            }
        }

        private void CalculateTotalCost()
        {
            if (CargoItems == null || CargoItems.Count == 0)
            {
                TotalCost = 0;
                return;
            }

            int baseCost = 100;

            double deliveryMultiplier = SelectedDeliveryType switch
            {
                "Экспресс" => 1.5,
                "Экономичная" => 0.7,
                _ => 1.0
            };

            double rateMultiplier = SelectedRate?.Ratio ?? 1.0;

            int totalWeightCost = 0;
            int totalVolumeCost = 0;

            foreach (var cargo in CargoItems)
            {
                totalWeightCost += (cargo.Weight ?? 0) * 10;
                totalVolumeCost += (cargo.Volume ?? 0) * 5;
            }

            TotalCost = (int)((baseCost + totalWeightCost + totalVolumeCost) * deliveryMultiplier * rateMultiplier);
        }

        private bool CanCreateOrder()
        {
            if (IsProcessing)
                return false;

            if (string.IsNullOrWhiteSpace(AddressFrom))
                return false;

            if (string.IsNullOrWhiteSpace(AddressTo))
                return false;

            if (SelectedRate == null)
                return false;

            if (CargoItems == null || CargoItems.Count == 0)
                return false;

            foreach (var cargo in CargoItems)
            {
                if (cargo.Weight == null || cargo.Weight <= 0)
                    return false;

                if (cargo.Volume == null || cargo.Volume <= 0)
                    return false;

                if (cargo.SelectedCargoType == null)
                    return false;
            }

            return true;
        }

        private async void CreateOrder()
        {
            if (string.IsNullOrWhiteSpace(AddressFrom))
            {
                ErrorMessage = "Укажите адрес отправления";
                HasError = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(AddressTo))
            {
                ErrorMessage = "Укажите адрес доставки";
                HasError = true;
                return;
            }

            if (SelectedRate == null)
            {
                ErrorMessage = "Выберите тариф";
                HasError = true;
                return;
            }

            if (CargoItems == null || CargoItems.Count == 0)
            {
                ErrorMessage = "Добавьте хотя бы один груз";
                HasError = true;
                return;
            }

            foreach (var cargo in CargoItems)
            {
                if (cargo.Weight == null || cargo.Weight <= 0)
                {
                    ErrorMessage = "Укажите корректный вес для всех грузов";
                    HasError = true;
                    return;
                }

                if (cargo.Volume == null || cargo.Volume <= 0)
                {
                    ErrorMessage = "Укажите корректный объём для всех грузов";
                    HasError = true;
                    return;
                }

                if (cargo.SelectedCargoType == null)
                {
                    ErrorMessage = "Выберите тип для всех грузов";
                    HasError = true;
                    return;
                }
            }

            IsProcessing = true;
            ClearError();

            try
            {
                var order = new Order
                {
                    AddressFrom = AddressFrom,
                    AddressTo = AddressTo,
                    DeliveryTipe = SelectedDeliveryType,
                    RateId = SelectedRate?.Id,
                    ClientId = _userSession?.UserId,
                    Status = "Новый",
                    Date = DateOnly.FromDateTime(DateTime.Now),
                    TimeStart = DateTime.Now,
                    Cost = TotalCost
                };

                await _unitOfWork.Orders.AddAsync(order);
                await _unitOfWork.SaveChangesAsync();

                foreach (var cargoItem in CargoItems)
                {
                    var cargo = new Cargo
                    {
                        OrderId = order.Id,
                        CargoTipeId = cargoItem.SelectedCargoType?.Id,
                        Weight = cargoItem.Weight,
                        Volume = cargoItem.Volume,
                        Description = cargoItem.Description
                    };

                    await _unitOfWork.Cargos.AddAsync(cargo);
                }

                await _unitOfWork.SaveChangesAsync();

                System.Windows.MessageBox.Show(
                    $"Заказ №{order.Id} успешно создан!\n\n" +
                    $"Откуда: {order.AddressFrom}\n" +
                    $"Куда: {order.AddressTo}\n" +
                    $"Количество грузов: {CargoItems.Count}\n" +
                    $"Сумма заказа: {TotalCost} руб.",
                    "Успех",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);

                ClearForm();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при создании заказа: {ex.Message}";
                HasError = true;
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private void ClearForm()
        {
            AddressFrom = string.Empty;
            AddressTo = string.Empty;
            SelectedDeliveryType = "Стандартная";
            SelectedRate = Rates.FirstOrDefault();

            CargoItems.Clear();

            Task.Run(async () =>
            {
                var cargoTypes = await _unitOfWork.CargoTipes.GetAllAsync();
                App.Current.Dispatcher.Invoke(() =>
                {
                    AddCargoWithTypes(cargoTypes);
                });
            });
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