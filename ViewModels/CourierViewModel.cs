using DS0.Models;
using DS0.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class CourierViewModel : INotifyPropertyChanged
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserSession _userSession;
        private string _welcomeMessage;

        private Departure _currentDeparture;
        private ObservableCollection<Order> _currentDepartureOrders;
        private bool _hasCurrentDeparture;
        private string _currentTransportName;

        private ObservableCollection<Order> _availableOrders;
        private ObservableCollection<Order> _selectedOrdersForDeparture;
        private ObservableCollection<Transport> _availableTransports;
        private Transport _selectedTransport;
        private bool _useCustomTransport;

        private int? _distance;
        private bool _isProcessing;

        private Dictionary<int, List<Cargo>> _orderCargos = new Dictionary<int, List<Cargo>>();

        public string CurrentTransportName
        {
            get => _currentTransportName;
            set
            {
                _currentTransportName = value;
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
        public Departure CurrentDeparture
        {
            get => _currentDeparture;
            set
            {
                _currentDeparture = value;
                OnPropertyChanged();
            }
        }
        public ObservableCollection<Order> CurrentDepartureOrders
        {
            get => _currentDepartureOrders;
            set
            {
                _currentDepartureOrders = value;
                OnPropertyChanged();
            }
        }
        public bool HasCurrentDeparture
        {
            get => _hasCurrentDeparture;
            set
            {
                _hasCurrentDeparture = value;
                OnPropertyChanged();
                ((RelayCommand)CreateDepartureCommand)?.RaiseCanExecuteChanged();
            }
        }
        public ObservableCollection<Order> AvailableOrders
        {
            get => _availableOrders;
            set
            {
                _availableOrders = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Order> SelectedOrdersForDeparture
        {
            get => _selectedOrdersForDeparture;
            set
            {
                _selectedOrdersForDeparture = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Transport> AvailableTransports
        {
            get => _availableTransports;
            set
            {
                _availableTransports = value;
                OnPropertyChanged();
            }
        }

        public Transport SelectedTransport
        {
            get => _selectedTransport;
            set
            {
                _selectedTransport = value;
                OnPropertyChanged();
                if (value != null)
                    UseCustomTransport = false;
                ((RelayCommand)CreateDepartureCommand)?.RaiseCanExecuteChanged();
            }
        }

        public bool UseCustomTransport
        {
            get => _useCustomTransport;
            set
            {
                _useCustomTransport = value;
                OnPropertyChanged();
                if (value)
                {
                    SelectedTransport = null;
                }
                ((RelayCommand)CreateDepartureCommand)?.RaiseCanExecuteChanged();
            }
        }

        public int? Distance
        {
            get => _distance;
            set
            {
                _distance = value;
                OnPropertyChanged();
                ((RelayCommand)CloseDepartureCommand).RaiseCanExecuteChanged();
            }
        }

        public bool IsProcessing
        {
            get => _isProcessing;
            set
            {
                _isProcessing = value;
                OnPropertyChanged();
                ((RelayCommand)CloseDepartureCommand).RaiseCanExecuteChanged();
            }
        }

        private bool AllOrdersCompleted
        {
            get
            {
                if (CurrentDepartureOrders == null || CurrentDepartureOrders.Count == 0)
                    return false;
                return CurrentDepartureOrders.All(o => o.Status == "Доставлен" || o.Status == "Отменен");
            }
        }

        public List<Cargo> GetOrderCargos(int orderId)
        {
            return _orderCargos.ContainsKey(orderId) ? _orderCargos[orderId] : new List<Cargo>();
        }

        public ICommand LoadDataCommand { get; }
        public ICommand MarkOrderAsDeliveredCommand { get; }
        public ICommand MarkOrderAsCancelledCommand { get; }
        public ICommand AddOrderToDepartureCommand { get; }
        public ICommand RemoveOrderFromDepartureCommand { get; }
        public ICommand CreateDepartureCommand { get; }
        public ICommand CloseDepartureCommand { get; }

        public event PropertyChangedEventHandler PropertyChanged;

        public CourierViewModel() : this(null, null) { }

        public CourierViewModel(IUnitOfWork unitOfWork, UserSession userSession)
        {
            _unitOfWork = unitOfWork ?? new UnitOfWork();
            _userSession = userSession;

            WelcomeMessage = userSession != null
                ? $"Личный кабинет курьера: {userSession.Login}"
                : "Личный кабинет курьера";

            CurrentDepartureOrders = new ObservableCollection<Order>();
            AvailableOrders = new ObservableCollection<Order>();
            SelectedOrdersForDeparture = new ObservableCollection<Order>();
            AvailableTransports = new ObservableCollection<Transport>();

            LoadDataCommand = new RelayCommand(async () => await LoadData());

            MarkOrderAsDeliveredCommand = new RelayCommand<object>(async param =>
            {
                if (param is Order order)
                {
                    await UpdateOrderStatus(order, "Доставлен");
                }
            });

            MarkOrderAsCancelledCommand = new RelayCommand<object>(async param =>
            {
                if (param is Order order)
                {
                    await UpdateOrderStatus(order, "Отменен");
                }
            });

            AddOrderToDepartureCommand = new RelayCommand<object>(param =>
            {
                if (param is Order order && AvailableOrders.Contains(order))
                {
                    AvailableOrders.Remove(order);
                    SelectedOrdersForDeparture.Add(order);
                    ((RelayCommand)CreateDepartureCommand).RaiseCanExecuteChanged();
                }
            });

            RemoveOrderFromDepartureCommand = new RelayCommand<object>(param =>
            {
                if (param is Order order && SelectedOrdersForDeparture.Contains(order))
                {
                    SelectedOrdersForDeparture.Remove(order);
                    AvailableOrders.Add(order);
                    ((RelayCommand)CreateDepartureCommand).RaiseCanExecuteChanged();
                }
            });

            CreateDepartureCommand = new RelayCommand(CreateDeparture, CanCreateDeparture);
            CloseDepartureCommand = new RelayCommand(CloseDeparture, () =>
                HasCurrentDeparture &&
                !IsProcessing &&
                CurrentDepartureOrders.All(o => o.Status == "Доставлен" || o.Status == "Отменен") &&
                Distance > 0);

            SelectedOrdersForDeparture.CollectionChanged += (s, e) =>
            {
                ((RelayCommand)CreateDepartureCommand).RaiseCanExecuteChanged();
            };

            _ = LoadData();

            ((RelayCommand)CreateDepartureCommand).RaiseCanExecuteChanged();
        }

        private async Task UpdateOrderStatus(Order order, string newStatus)
        {
            try
            {
                order.Status = newStatus;
                _unitOfWork.Orders.Update(order);
                await _unitOfWork.SaveChangesAsync();

                await LoadData();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}",
                    "Ошибка", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void CheckAllOrdersCompleted()
        {
            bool allCompleted = CurrentDepartureOrders.All(o => o.Status == "Доставлен" || o.Status == "Отменен");

            ((RelayCommand)CloseDepartureCommand).RaiseCanExecuteChanged();

            System.Diagnostics.Debug.WriteLine($"All orders completed: {allCompleted}");
        }

        private bool CanCreateDeparture()
        {
            if (HasCurrentDeparture) return false;
            if (SelectedOrdersForDeparture == null || SelectedOrdersForDeparture.Count == 0) return false;
            if (!UseCustomTransport && SelectedTransport == null) return false;
            return true;
        }

        private async void CreateDeparture()
        {
            if (!CanCreateDeparture()) return;

            try
            {
                var departure = new Departure
                {
                    CourierId = _userSession?.UserId,
                    TimeStart = DateTime.Now,
                    Status = "Активный",
                    TransportId = UseCustomTransport ? null : SelectedTransport?.Id
                };

                await _unitOfWork.Departures.AddAsync(departure);
                await _unitOfWork.SaveChangesAsync();

                foreach (var order in SelectedOrdersForDeparture)
                {
                    order.DepartureId = departure.Id;
                    order.Status = "В пути";
                    _unitOfWork.Orders.Update(order);
                }

                await _unitOfWork.SaveChangesAsync();

                System.Windows.MessageBox.Show(
                    $"Выезд №{departure.Id} успешно создан!\n" +
                    $"Количество заказов: {SelectedOrdersForDeparture.Count}",
                    "Успех",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);

                SelectedOrdersForDeparture.Clear();
                SelectedTransport = null;
                UseCustomTransport = false;

                await LoadData();

                ((RelayCommand)CreateDepartureCommand).RaiseCanExecuteChanged();
                ((RelayCommand)CloseDepartureCommand).RaiseCanExecuteChanged();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Ошибка при создании выезда: {ex.Message}",
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
        }

        private async void CloseDeparture()
        {
            if (!(HasCurrentDeparture && !IsProcessing &&
                  CurrentDepartureOrders.All(o => o.Status == "Доставлен" || o.Status == "Отменен") &&
                  Distance > 0))
                return;

            IsProcessing = true;

            try
            {
                CurrentDeparture.Status = "Завершен";
                CurrentDeparture.TimeOver = DateTime.Now;
                CurrentDeparture.Distance = Distance;

                _unitOfWork.Departures.Update(CurrentDeparture);
                await _unitOfWork.SaveChangesAsync();

                System.Windows.MessageBox.Show(
                    $"Выезд №{CurrentDeparture.Id} завершён!\n" +
                    $"Пройденная дистанция: {Distance} км",
                    "Успех",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Information);

                Distance = null;

                await LoadData();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show(
                    $"Ошибка при закрытии выезда: {ex.Message}",
                    "Ошибка",
                    System.Windows.MessageBoxButton.OK,
                    System.Windows.MessageBoxImage.Error);
            }
            finally
            {
                IsProcessing = false;
            }
        }

        private async Task LoadData()
        {
            try
            {
                var allCargos = await _unitOfWork.Cargos.GetAllAsync();
                _orderCargos = allCargos
                    .Where(c => c.OrderId != null)
                    .GroupBy(c => c.OrderId.Value)
                    .ToDictionary(g => g.Key, g => g.ToList());

                var allDepartures = await _unitOfWork.Departures.GetAllAsync();
                CurrentDeparture = allDepartures.FirstOrDefault(d =>
                    d.CourierId == _userSession?.UserId &&
                    d.Status != "Завершен" &&
                    d.Status != "Отменен");

                HasCurrentDeparture = CurrentDeparture != null;

                if (HasCurrentDeparture)
                {
                    if (CurrentDeparture.TransportId != null)
                    {
                        var transport = await _unitOfWork.Transports.GetByIdAsync(CurrentDeparture.TransportId.Value);
                        CurrentTransportName = transport?.Name ?? "Не указан";
                    }
                    else
                    {
                        CurrentTransportName = "Не указан";
                    }

                    var allOrders = await _unitOfWork.Orders.GetAllAsync();
                    var orders = allOrders.Where(o => o.DepartureId == CurrentDeparture.Id).ToList();

                    foreach (var order in orders)
                    {
                        if (_orderCargos.ContainsKey(order.Id))
                        {
                            order.Cargos = _orderCargos[order.Id];
                        }
                    }

                    CurrentDepartureOrders = new ObservableCollection<Order>(orders);
                    CheckAllOrdersCompleted();
                }
                else
                {
                    CurrentTransportName = "Нет активного выезда";
                }

                var allOrdersForAvailable = await _unitOfWork.Orders.GetAllAsync();
                var available = allOrdersForAvailable.Where(o =>
                    o.DepartureId == null &&
                    o.Status != "Доставлен" &&
                    o.Status != "Отменен").ToList();

                foreach (var order in available)
                {
                    if (_orderCargos.ContainsKey(order.Id))
                    {
                        order.Cargos = _orderCargos[order.Id];
                    }
                }

                AvailableOrders = new ObservableCollection<Order>(available);

                var transports = await _unitOfWork.Transports.GetAllAsync();
                AvailableTransports = new ObservableCollection<Transport>(transports);

                ((RelayCommand)CreateDepartureCommand).RaiseCanExecuteChanged();
                ((RelayCommand)CloseDepartureCommand).RaiseCanExecuteChanged();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}