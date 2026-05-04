using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;
using System.Diagnostics;

namespace DS0
{
    public partial class MainWindow : Window
    {
        private MainWindowViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
        }

        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                Debug.WriteLine("Инициализация...");

                _viewModel = new MainWindowViewModel();

                _viewModel.Main.ShowMessageRequested += (s, ev) =>
                {
                    var icon = ev.Type switch
                    {
                        MainViewModel.MessageType.Error => MessageBoxImage.Error,
                        MainViewModel.MessageType.Warning => MessageBoxImage.Warning,
                        MainViewModel.MessageType.Success => MessageBoxImage.Information,
                        _ => MessageBoxImage.Information
                    };
                    MessageBox.Show(ev.Message, "Сообщение", MessageBoxButton.OK, icon);
                };

                _viewModel.Main.ConfirmationRequested += (s, ev) =>
                {
                    var result = MessageBox.Show(ev.Message, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
                    ev.Result = result == MessageBoxResult.Yes;
                };

                _viewModel.Main.EditClientRequested += (s, ev) =>
                {
                    var dialog = new ClientEditWindow(ev.UnitOfWork, ev.Client);
                    ev.DialogResult = dialog.ShowDialog();
                    if (ev.DialogResult == true)
                        ev.ResultClient = dialog.GetClient();
                };

                _viewModel.Main.EditDiscountRequested += async (s, ev) =>
                {
                    var input = new InputDialog("Назначить скидку",
                        $"Введите размер скидки для клиента {ev.Client.Name ?? ev.Client.Login} (0-100):",
                        ev.Client.Discount?.ToString() ?? "0");

                    if (input.ShowDialog() == true)
                    {
                        if (int.TryParse(input.Answer, out int discount) && discount >= 0 && discount <= 100)
                        {
                            using (var unitOfWork = new UnitOfWork())
                            {
                                var client = await unitOfWork.Clients.GetByIdAsync(ev.Client.Id);
                                if (client != null)
                                {
                                    client.Discount = discount;
                                    unitOfWork.Clients.Update(client);
                                    await unitOfWork.SaveChangesAsync();
                                    await _viewModel.Main.LoadDataAsync();

                                    MessageBox.Show($"Скидка {discount}% назначена клиенту!", "Успех",
                                        MessageBoxButton.OK, MessageBoxImage.Information);
                                }
                            }
                        }
                        else
                        {
                            MessageBox.Show("Введите корректное число от 0 до 100!", "Ошибка",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                        }
                    }
                };

                _viewModel.Main.EditCourierRequested += (s, ev) =>
                {
                    var dialog = new CourierEditWindow(ev.UnitOfWork, ev.Courier);
                    ev.DialogResult = dialog.ShowDialog();
                    if (ev.DialogResult == true)
                        ev.ResultCourier = dialog.GetCourier();
                };

                _viewModel.Main.EditTransportRequested += async (s, ev) =>
                {
                    var dialog = new TransportEditWindow(ev.UnitOfWork, ev.Transport);
                    if (dialog.ShowDialog() == true)
                    {
                        await _viewModel.Main.LoadDataAsync();
                    }
                };

                _viewModel.Main.EditRateRequested += (s, ev) =>
                {
                    var dialog = new RateEditWindow(ev.UnitOfWork, ev.Rate);
                    ev.DialogResult = dialog.ShowDialog();
                    if (ev.DialogResult == true)
                        ev.ResultRate = dialog.GetRate();
                };

                _viewModel.Main.EditCargoTypeRequested += (s, ev) =>
                {
                    var dialog = new CargoTypeEditWindow(ev.UnitOfWork, ev.CargoType);
                    ev.DialogResult = dialog.ShowDialog();
                    if (ev.DialogResult == true)
                        ev.ResultCargoType = dialog.GetCargoType();
                };

                _viewModel.Main.EditTransportTypeRequested += (s, ev) =>
                {
                    var dialog = new TransportTypeEditWindow(ev.UnitOfWork, ev.TransportType);
                    ev.DialogResult = dialog.ShowDialog();
                    if (ev.DialogResult == true)
                        ev.ResultTransportType = dialog.GetTransportType();
                };

                this.DataContext = _viewModel;
                Debug.WriteLine("DataContext установлен");

                Debug.WriteLine("Начинаем загрузку данных...");
                await _viewModel.Main.LoadDataAsync();
                Debug.WriteLine("Загрузка данных завершена");

                Debug.WriteLine($"Клиентов загружено: {_viewModel.Main.Clients.Count}");
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine($"ОШИБКА: {ex.Message}");
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}