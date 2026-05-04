using DS0.Models;
using DS0.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace DS0.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Client> _clients;
        private ObservableCollection<Courier> _couriers;
        private ObservableCollection<Transport> _transports;
        private ObservableCollection<Rate> _rates;
        private ObservableCollection<CargoTipe> _cargoTipes;
        private ObservableCollection<TransportTipe> _transportTipes;

        private string _clientSearchText;
        private ObservableCollection<Client> _filteredClients;
        private Client _selectedClient;
        private Courier _selectedCourier;
        private Transport _selectedTransport;
        private Rate _selectedRate;
        private CargoTipe _selectedCargoType;
        private TransportTipe _selectedTransportType;

        public ObservableCollection<Client> Clients
        {
            get => _clients;
            set
            {
                _clients = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Courier> Couriers
        {
            get => _couriers;
            set
            {
                _couriers = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Transport> Transports
        {
            get => _transports;
            set
            {
                _transports = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<Rate> Rates
        {
            get => _rates;
            set
            {
                _rates = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<CargoTipe> CargoTipes
        {
            get => _cargoTipes;
            set
            {
                _cargoTipes = value;
                OnPropertyChanged();
            }
        }

        public ObservableCollection<TransportTipe> TransportTipes
        {
            get => _transportTipes;
            set
            {
                _transportTipes = value;
                OnPropertyChanged();
            }
        }

        public string ClientSearchText
        {
            get => _clientSearchText;
            set
            {
                _clientSearchText = value;
                OnPropertyChanged();
                FilterClients();
            }
        }

        public ObservableCollection<Client> FilteredClients
        {
            get => _filteredClients;
            set
            {
                _filteredClients = value;
                OnPropertyChanged();
            }
        }

        public Client SelectedClient
        {
            get => _selectedClient;
            set
            {
                _selectedClient = value;
                OnPropertyChanged();
                ((RelayCommand)EditClientCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)DeleteClientCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)SetDiscountCommand)?.RaiseCanExecuteChanged();
            }
        }

        public Courier SelectedCourier
        {
            get => _selectedCourier;
            set
            {
                _selectedCourier = value;
                OnPropertyChanged();
                ((RelayCommand)EditCourierCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCourierCommand)?.RaiseCanExecuteChanged();
            }
        }

        public Transport SelectedTransport
        {
            get => _selectedTransport;
            set
            {
                _selectedTransport = value;
                OnPropertyChanged();
                ((RelayCommand)EditTransportCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)DeleteTransportCommand)?.RaiseCanExecuteChanged();
            }
        }

        public Rate SelectedRate
        {
            get => _selectedRate;
            set
            {
                _selectedRate = value;
                OnPropertyChanged();
                ((RelayCommand)EditRateCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)DeleteRateCommand)?.RaiseCanExecuteChanged();
            }
        }

        public CargoTipe SelectedCargoType
        {
            get => _selectedCargoType;
            set
            {
                _selectedCargoType = value;
                OnPropertyChanged();
                ((RelayCommand)EditCargoTypeCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)DeleteCargoTypeCommand)?.RaiseCanExecuteChanged();
            }
        }

        public TransportTipe SelectedTransportType
        {
            get => _selectedTransportType;
            set
            {
                _selectedTransportType = value;
                OnPropertyChanged();
                ((RelayCommand)EditTransportTypeCommand)?.RaiseCanExecuteChanged();
                ((RelayCommand)DeleteTransportTypeCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand AddClientCommand { get; }
        public ICommand EditClientCommand { get; }
        public ICommand DeleteClientCommand { get; }
        public ICommand SetDiscountCommand { get; }
        public ICommand ClearClientSearchCommand { get; }

        public ICommand AddCourierCommand { get; }
        public ICommand EditCourierCommand { get; }
        public ICommand DeleteCourierCommand { get; }

        public ICommand AddTransportCommand { get; }
        public ICommand EditTransportCommand { get; }
        public ICommand DeleteTransportCommand { get; }

        public ICommand AddRateCommand { get; }
        public ICommand EditRateCommand { get; }
        public ICommand DeleteRateCommand { get; }

        public ICommand AddCargoTypeCommand { get; }
        public ICommand EditCargoTypeCommand { get; }
        public ICommand DeleteCargoTypeCommand { get; }

        public ICommand AddTransportTypeCommand { get; }
        public ICommand EditTransportTypeCommand { get; }
        public ICommand DeleteTransportTypeCommand { get; }

        public ICommand LoadDataCommand { get; }

        public event EventHandler<MessageEventArgs> ShowMessageRequested;
        public event EventHandler<ConfirmationEventArgs> ConfirmationRequested;
        public event EventHandler<ClientEditEventArgs> EditClientRequested;
        public event EventHandler<DiscountEditEventArgs> EditDiscountRequested;
        public event EventHandler<CourierEditEventArgs> EditCourierRequested;
        public event EventHandler<TransportEditEventArgs> EditTransportRequested;
        public event EventHandler<RateEditEventArgs> EditRateRequested;
        public event EventHandler<CargoTypeEditEventArgs> EditCargoTypeRequested;
        public event EventHandler<TransportTypeEditEventArgs> EditTransportTypeRequested;

        public MainViewModel()
        {
            _clients = new ObservableCollection<Client>();
            _filteredClients = new ObservableCollection<Client>();
            _couriers = new ObservableCollection<Courier>();
            _transports = new ObservableCollection<Transport>();
            _rates = new ObservableCollection<Rate>();
            _cargoTipes = new ObservableCollection<CargoTipe>();
            _transportTipes = new ObservableCollection<TransportTipe>();

            AddClientCommand = new RelayCommand(AddClient);
            EditClientCommand = new RelayCommand(EditClient, () => SelectedClient != null);
            DeleteClientCommand = new RelayCommand(DeleteClient, () => SelectedClient != null);
            SetDiscountCommand = new RelayCommand(SetDiscount, () => SelectedClient != null);
            ClearClientSearchCommand = new RelayCommand(ClearClientSearch);

            AddCourierCommand = new RelayCommand(AddCourier);
            EditCourierCommand = new RelayCommand(EditCourier, () => SelectedCourier != null);
            DeleteCourierCommand = new RelayCommand(DeleteCourier, () => SelectedCourier != null);

            AddTransportCommand = new RelayCommand(AddTransport);
            EditTransportCommand = new RelayCommand(EditTransport, () => SelectedTransport != null);
            DeleteTransportCommand = new RelayCommand(DeleteTransport, () => SelectedTransport != null);

            AddRateCommand = new RelayCommand(AddRate);
            EditRateCommand = new RelayCommand(EditRate, () => SelectedRate != null);
            DeleteRateCommand = new RelayCommand(DeleteRate, () => SelectedRate != null);

            AddCargoTypeCommand = new RelayCommand(AddCargoType);
            EditCargoTypeCommand = new RelayCommand(EditCargoType, () => SelectedCargoType != null);
            DeleteCargoTypeCommand = new RelayCommand(DeleteCargoType, () => SelectedCargoType != null);

            AddTransportTypeCommand = new RelayCommand(AddTransportType);
            EditTransportTypeCommand = new RelayCommand(EditTransportType, () => SelectedTransportType != null);
            DeleteTransportTypeCommand = new RelayCommand(DeleteTransportType, () => SelectedTransportType != null);

            LoadDataCommand = new RelayCommand(async () => await LoadDataAsync());

            _ = LoadDataAsync();
        }

        public async Task LoadDataAsync()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var clients = await unitOfWork.Clients.GetAllAsync();
                    var couriers = await unitOfWork.Couriers.GetAllAsync();
                    var transports = await unitOfWork.Transports.GetAllAsync();
                    var rates = await unitOfWork.Rates.GetAllAsync();
                    var cargoTypes = await unitOfWork.CargoTipes.GetAllAsync();
                    var transportTypes = await unitOfWork.TransportTipes.GetAllAsync();

                    await Application.Current.Dispatcher.InvokeAsync(() =>
                    {
                        Clients.Clear();
                        foreach (var item in clients) Clients.Add(item);

                        Couriers.Clear();
                        foreach (var item in couriers) Couriers.Add(item);

                        Transports.Clear();
                        foreach (var item in transports) Transports.Add(item);

                        Rates.Clear();
                        foreach (var item in rates) Rates.Add(item);

                        CargoTipes.Clear();
                        foreach (var item in cargoTypes) CargoTipes.Add(item);

                        TransportTipes.Clear();
                        foreach (var item in transportTypes) TransportTipes.Add(item);

                        FilteredClients = new ObservableCollection<Client>(Clients);

                        SelectedClient = null;
                        SelectedCourier = null;
                        SelectedTransport = null;
                        SelectedRate = null;
                        SelectedCargoType = null;
                        SelectedTransportType = null;

                        ((RelayCommand)EditClientCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)DeleteClientCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)SetDiscountCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)EditCourierCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)DeleteCourierCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)EditTransportCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)DeleteTransportCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)EditRateCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)DeleteRateCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)EditCargoTypeCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)DeleteCargoTypeCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)EditTransportTypeCommand)?.RaiseCanExecuteChanged();
                        ((RelayCommand)DeleteTransportTypeCommand)?.RaiseCanExecuteChanged();
                    });
                }
            }
            catch (Exception ex)
            {
                await Application.Current.Dispatcher.InvokeAsync(() =>
                {
                    ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка загрузки данных: {ex.Message}", MessageType.Error));
                });
            }
        }

        private void FilterClients()
        {
            if (Clients == null) return;

            if (string.IsNullOrWhiteSpace(ClientSearchText))
            {
                FilteredClients = new ObservableCollection<Client>(Clients);
            }
            else
            {
                var search = ClientSearchText.ToLower().Trim();
                var filtered = Clients.Where(c =>
                    (c.Name != null && c.Name.ToLower().Contains(search)) ||
                    (c.Email != null && c.Email.ToLower().Contains(search)) ||
                    (c.Phone != null && c.Phone.Contains(search)) ||
                    (c.Login != null && c.Login.ToLower().Contains(search)) ||
                    (c.Address != null && c.Address.ToLower().Contains(search))
                );
                FilteredClients = new ObservableCollection<Client>(filtered);
            }
        }

        private void ClearClientSearch()
        {
            ClientSearchText = string.Empty;
        }

        private async void AddClient()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new ClientEditEventArgs { UnitOfWork = unitOfWork };
                    EditClientRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultClient != null)
                    {
                        await unitOfWork.Clients.AddAsync(args.ResultClient);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Клиент успешно добавлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка добавления клиента: {ex.Message}", MessageType.Error));
            }
        }

        private async void EditClient()
        {
            if (SelectedClient == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new ClientEditEventArgs { UnitOfWork = unitOfWork, Client = SelectedClient };
                    EditClientRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultClient != null)
                    {
                        unitOfWork.Clients.Update(args.ResultClient);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Данные клиента обновлены!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка редактирования клиента: {ex.Message}", MessageType.Error));
            }
        }

        private async void DeleteClient()
        {
            if (SelectedClient == null) return;

            var confirmArgs = new ConfirmationEventArgs($"Вы уверены, что хотите удалить клиента {SelectedClient.Name ?? SelectedClient.Login}?");
            ConfirmationRequested?.Invoke(this, confirmArgs);
            if (confirmArgs.Result != true) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var orders = await unitOfWork.Orders.FindAsync(o => o.ClientId == SelectedClient.Id);
                    if (orders.Any())
                    {
                        ShowMessageRequested?.Invoke(this, new MessageEventArgs(
                            "Нельзя удалить клиента, у которого есть заказы! Сначала удалите все заказы клиента.",
                            MessageType.Warning));
                        return;
                    }

                    unitOfWork.Clients.Delete(SelectedClient);
                    await unitOfWork.SaveChangesAsync();
                    await LoadDataAsync();

                    ShowMessageRequested?.Invoke(this, new MessageEventArgs("Клиент удален!", MessageType.Success));
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка удаления клиента: {ex.Message}", MessageType.Error));
            }
        }

        private void SetDiscount()
        {
            if (SelectedClient == null) return;

            var args = new DiscountEditEventArgs { Client = SelectedClient };
            EditDiscountRequested?.Invoke(this, args);
        }

        private async void AddCourier()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new CourierEditEventArgs { UnitOfWork = unitOfWork };
                    EditCourierRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultCourier != null)
                    {
                        await unitOfWork.Couriers.AddAsync(args.ResultCourier);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Курьер успешно добавлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка добавления курьера: {ex.Message}", MessageType.Error));
            }
        }

        private async void EditCourier()
        {
            if (SelectedCourier == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new CourierEditEventArgs { UnitOfWork = unitOfWork, Courier = SelectedCourier };
                    EditCourierRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultCourier != null)
                    {
                        unitOfWork.Couriers.Update(args.ResultCourier);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Данные курьера обновлены!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка редактирования курьера: {ex.Message}", MessageType.Error));
            }
        }

        private async void DeleteCourier()
        {
            if (SelectedCourier == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var departures = await unitOfWork.Departures.FindAsync(d =>
                        d.CourierId == SelectedCourier.Id &&
                        (d.Status == "Активный" || d.Status == "В пути"));

                    if (departures.Any())
                    {
                        ShowMessageRequested?.Invoke(this, new MessageEventArgs(
                            "Нельзя уволить курьера с активными выездами! Сначала завершите все выезды.",
                            MessageType.Warning));
                        return;
                    }

                    var confirmArgs = new ConfirmationEventArgs($"Вы уверены, что хотите уволить курьера {SelectedCourier.Name}?");
                    ConfirmationRequested?.Invoke(this, confirmArgs);
                    if (confirmArgs.Result != true) return;

                    unitOfWork.Couriers.Delete(SelectedCourier);
                    await unitOfWork.SaveChangesAsync();
                    await LoadDataAsync();

                    ShowMessageRequested?.Invoke(this, new MessageEventArgs("Курьер уволен!", MessageType.Success));
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка удаления курьера: {ex.Message}", MessageType.Error));
            }
        }

        private async void AddTransport()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new TransportEditEventArgs { UnitOfWork = unitOfWork };
                    EditTransportRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultTransport != null)
                    {
                        await unitOfWork.Transports.AddAsync(args.ResultTransport);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Транспорт успешно добавлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка добавления транспорта: {ex.Message}", MessageType.Error));
            }
        }

        private async void EditTransport()
        {
            if (SelectedTransport == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new TransportEditEventArgs { UnitOfWork = unitOfWork, Transport = SelectedTransport };
                    EditTransportRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultTransport != null)
                    {
                        unitOfWork.Transports.Update(args.ResultTransport);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Данные транспорта обновлены!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка редактирования транспорта: {ex.Message}", MessageType.Error));
            }
        }

        private async void DeleteTransport()
        {
            if (SelectedTransport == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var departures = await unitOfWork.Departures.FindAsync(d => d.TransportId == SelectedTransport.Id);
                    if (departures.Any())
                    {
                        ShowMessageRequested?.Invoke(this, new MessageEventArgs(
                            "Нельзя удалить транспорт, который используется в выездах!",
                            MessageType.Warning));
                        return;
                    }

                    var confirmArgs = new ConfirmationEventArgs($"Вы уверены, что хотите удалить транспорт {SelectedTransport.Name}?");
                    ConfirmationRequested?.Invoke(this, confirmArgs);
                    if (confirmArgs.Result != true) return;

                    unitOfWork.Transports.Delete(SelectedTransport);
                    await unitOfWork.SaveChangesAsync();
                    await LoadDataAsync();

                    ShowMessageRequested?.Invoke(this, new MessageEventArgs("Транспорт удален!", MessageType.Success));
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка удаления транспорта: {ex.Message}", MessageType.Error));
            }
        }

        private async void AddRate()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new RateEditEventArgs { UnitOfWork = unitOfWork };
                    EditRateRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultRate != null)
                    {
                        await unitOfWork.Rates.AddAsync(args.ResultRate);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тариф успешно добавлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка добавления тарифа: {ex.Message}", MessageType.Error));
            }
        }

        private async void EditRate()
        {
            if (SelectedRate == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new RateEditEventArgs { UnitOfWork = unitOfWork, Rate = SelectedRate };
                    EditRateRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultRate != null)
                    {
                        unitOfWork.Rates.Update(args.ResultRate);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тариф обновлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка редактирования тарифа: {ex.Message}", MessageType.Error));
            }
        }

        private async void DeleteRate()
        {
            if (SelectedRate == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var orders = await unitOfWork.Orders.FindAsync(o => o.RateId == SelectedRate.Id);
                    if (orders.Any())
                    {
                        ShowMessageRequested?.Invoke(this, new MessageEventArgs(
                            "Нельзя удалить тариф, который используется в заказах!",
                            MessageType.Warning));
                        return;
                    }

                    var confirmArgs = new ConfirmationEventArgs($"Вы уверены, что хотите удалить тариф {SelectedRate.Name}?");
                    ConfirmationRequested?.Invoke(this, confirmArgs);
                    if (confirmArgs.Result != true) return;

                    unitOfWork.Rates.Delete(SelectedRate);
                    await unitOfWork.SaveChangesAsync();
                    await LoadDataAsync();

                    ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тариф удален!", MessageType.Success));
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка удаления тарифа: {ex.Message}", MessageType.Error));
            }
        }

        private async void AddCargoType()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new CargoTypeEditEventArgs { UnitOfWork = unitOfWork };
                    EditCargoTypeRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultCargoType != null)
                    {
                        await unitOfWork.CargoTipes.AddAsync(args.ResultCargoType);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тип груза успешно добавлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка добавления типа груза: {ex.Message}", MessageType.Error));
            }
        }

        private async void EditCargoType()
        {
            if (SelectedCargoType == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new CargoTypeEditEventArgs { UnitOfWork = unitOfWork, CargoType = SelectedCargoType };
                    EditCargoTypeRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultCargoType != null)
                    {
                        unitOfWork.CargoTipes.Update(args.ResultCargoType);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тип груза обновлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка редактирования типа груза: {ex.Message}", MessageType.Error));
            }
        }

        private async void DeleteCargoType()
        {
            if (SelectedCargoType == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var cargos = await unitOfWork.Cargos.FindAsync(c => c.CargoTipeId == SelectedCargoType.Id);
                    if (cargos.Any())
                    {
                        ShowMessageRequested?.Invoke(this, new MessageEventArgs(
                            "Нельзя удалить тип груза, который используется в грузах!",
                            MessageType.Warning));
                        return;
                    }

                    var confirmArgs = new ConfirmationEventArgs($"Вы уверены, что хотите удалить тип груза {SelectedCargoType.Name}?");
                    ConfirmationRequested?.Invoke(this, confirmArgs);
                    if (confirmArgs.Result != true) return;

                    unitOfWork.CargoTipes.Delete(SelectedCargoType);
                    await unitOfWork.SaveChangesAsync();
                    await LoadDataAsync();

                    ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тип груза удален!", MessageType.Success));
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка удаления типа груза: {ex.Message}", MessageType.Error));
            }
        }

        private async void AddTransportType()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new TransportTypeEditEventArgs { UnitOfWork = unitOfWork };
                    EditTransportTypeRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultTransportType != null)
                    {
                        await unitOfWork.TransportTipes.AddAsync(args.ResultTransportType);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тип транспорта успешно добавлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка добавления типа транспорта: {ex.Message}", MessageType.Error));
            }
        }

        private async void EditTransportType()
        {
            if (SelectedTransportType == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var args = new TransportTypeEditEventArgs { UnitOfWork = unitOfWork, TransportType = SelectedTransportType };
                    EditTransportTypeRequested?.Invoke(this, args);

                    if (args.DialogResult == true && args.ResultTransportType != null)
                    {
                        unitOfWork.TransportTipes.Update(args.ResultTransportType);
                        await unitOfWork.SaveChangesAsync();
                        await LoadDataAsync();

                        ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тип транспорта обновлен!", MessageType.Success));
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка редактирования типа транспорта: {ex.Message}", MessageType.Error));
            }
        }

        private async void DeleteTransportType()
        {
            if (SelectedTransportType == null) return;

            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var transports = await unitOfWork.Transports.FindAsync(t => t.TransportTipeId == SelectedTransportType.Id);
                    if (transports.Any())
                    {
                        ShowMessageRequested?.Invoke(this, new MessageEventArgs(
                            "Нельзя удалить тип транспорта, который используется в транспорте!",
                            MessageType.Warning));
                        return;
                    }

                    var confirmArgs = new ConfirmationEventArgs($"Вы уверены, что хотите удалить тип транспорта {SelectedTransportType.Model}?");
                    ConfirmationRequested?.Invoke(this, confirmArgs);
                    if (confirmArgs.Result != true) return;

                    unitOfWork.TransportTipes.Delete(SelectedTransportType);
                    await unitOfWork.SaveChangesAsync();
                    await LoadDataAsync();

                    ShowMessageRequested?.Invoke(this, new MessageEventArgs("Тип транспорта удален!", MessageType.Success));
                }
            }
            catch (Exception ex)
            {
                ShowMessageRequested?.Invoke(this, new MessageEventArgs($"Ошибка удаления типа транспорта: {ex.Message}", MessageType.Error));
            }
        }

        public class MessageEventArgs : EventArgs
        {
            public string Message { get; }
            public MessageType Type { get; }
            public MessageEventArgs(string message, MessageType type = MessageType.Information)
            {
                Message = message;
                Type = type;
            }
        }

        public enum MessageType { Information, Warning, Error, Success }

        public class ConfirmationEventArgs : EventArgs
        {
            public string Message { get; }
            public bool? Result { get; set; }
            public ConfirmationEventArgs(string message) => Message = message;
        }

        public class ClientEditEventArgs : EventArgs
        {
            public IUnitOfWork UnitOfWork { get; set; }
            public Client Client { get; set; }
            public bool? DialogResult { get; set; }
            public Client ResultClient { get; set; }
        }

        public class DiscountEditEventArgs : EventArgs
        {
            public Client Client { get; set; }
        }

        public class CourierEditEventArgs : EventArgs
        {
            public IUnitOfWork UnitOfWork { get; set; }
            public Courier Courier { get; set; }
            public bool? DialogResult { get; set; }
            public Courier ResultCourier { get; set; }
        }

        public class TransportEditEventArgs : EventArgs
        {
            public IUnitOfWork UnitOfWork { get; set; }
            public Transport Transport { get; set; }
            public bool? DialogResult { get; set; }
            public Transport ResultTransport { get; set; }
        }

        public class RateEditEventArgs : EventArgs
        {
            public IUnitOfWork UnitOfWork { get; set; }
            public Rate Rate { get; set; }
            public bool? DialogResult { get; set; }
            public Rate ResultRate { get; set; }
        }

        public class CargoTypeEditEventArgs : EventArgs
        {
            public IUnitOfWork UnitOfWork { get; set; }
            public CargoTipe CargoType { get; set; }
            public bool? DialogResult { get; set; }
            public CargoTipe ResultCargoType { get; set; }
        }

        public class TransportTypeEditEventArgs : EventArgs
        {
            public IUnitOfWork UnitOfWork { get; set; }
            public TransportTipe TransportType { get; set; }
            public bool? DialogResult { get; set; }
            public TransportTipe ResultTransportType { get; set; }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}