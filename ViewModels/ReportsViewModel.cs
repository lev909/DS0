using DS0.Models;
using DS0.Repositories;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Win32;
using System.IO;
using System.Text;

namespace DS0.ViewModels
{
    public class ReportsViewModel : INotifyPropertyChanged
    {
        private DateTime _startDate;
        private DateTime _endDate;
        private string _selectedPeriod;

        private int _ordersCount;
        private decimal _totalRevenue;
        private decimal _averageCheck;
        private ObservableCollection<StatusDistribution> _statusDistribution;
        private ObservableCollection<DeliveryTypeDistribution> _deliveryTypeDistribution;

        private ObservableCollection<CourierReport> _courierReports;

        private ObservableCollection<ClientReport> _clientReports;

        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); }
        }

        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); }
        }

        public string SelectedPeriod
        {
            get => _selectedPeriod;
            set
            {
                _selectedPeriod = value;
                OnPropertyChanged();
                UpdatePeriod();
            }
        }

        public int OrdersCount
        {
            get => _ordersCount;
            set { _ordersCount = value; OnPropertyChanged(); }
        }

        public decimal TotalRevenue
        {
            get => _totalRevenue;
            set { _totalRevenue = value; OnPropertyChanged(); }
        }

        public decimal AverageCheck
        {
            get => _averageCheck;
            set { _averageCheck = value; OnPropertyChanged(); }
        }

        public ObservableCollection<StatusDistribution> StatusDistribution
        {
            get => _statusDistribution;
            set { _statusDistribution = value; OnPropertyChanged(); }
        }

        public ObservableCollection<DeliveryTypeDistribution> DeliveryTypeDistribution
        {
            get => _deliveryTypeDistribution;
            set { _deliveryTypeDistribution = value; OnPropertyChanged(); }
        }

        public ObservableCollection<CourierReport> CourierReports
        {
            get => _courierReports;
            set { _courierReports = value; OnPropertyChanged(); }
        }

        public ObservableCollection<ClientReport> ClientReports
        {
            get => _clientReports;
            set { _clientReports = value; OnPropertyChanged(); }
        }

        public ObservableCollection<string> Periods { get; set; }

        public ICommand LoadOrdersReportCommand { get; }
        public ICommand LoadCouriersReportCommand { get; }
        public ICommand LoadClientsReportCommand { get; }
        public ICommand ExportOrdersReportCommand { get; }
        public ICommand ExportCouriersReportCommand { get; }
        public ICommand ExportClientsReportCommand { get; }

        public ReportsViewModel()
        {
            Periods = new ObservableCollection<string>
            {
                "День",
                "Неделя",
                "Месяц",
                "Произвольный"
            };
            SelectedPeriod = "Месяц";

            StartDate = DateTime.Now.AddMonths(-1);
            EndDate = DateTime.Now;

            StatusDistribution = new ObservableCollection<StatusDistribution>();
            DeliveryTypeDistribution = new ObservableCollection<DeliveryTypeDistribution>();
            CourierReports = new ObservableCollection<CourierReport>();
            ClientReports = new ObservableCollection<ClientReport>();

            LoadOrdersReportCommand = new RelayCommand(LoadOrdersReport);
            LoadCouriersReportCommand = new RelayCommand(LoadCouriersReport);
            LoadClientsReportCommand = new RelayCommand(LoadClientsReport);

            ExportOrdersReportCommand = new RelayCommand(() => ExportReport("Orders"));
            ExportCouriersReportCommand = new RelayCommand(() => ExportReport("Couriers"));
            ExportClientsReportCommand = new RelayCommand(() => ExportReport("Clients"));
        }

        private void UpdatePeriod()
        {
            switch (SelectedPeriod)
            {
                case "День":
                    StartDate = DateTime.Now.Date;
                    EndDate = DateTime.Now.Date.AddDays(1).AddSeconds(-1);
                    break;
                case "Неделя":
                    StartDate = DateTime.Now.AddDays(-7).Date;
                    EndDate = DateTime.Now;
                    break;
                case "Месяц":
                    StartDate = DateTime.Now.AddMonths(-1).Date;
                    EndDate = DateTime.Now;
                    break;
            }
        }

        private async void LoadOrdersReport()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var orders = await unitOfWork.Orders.FindAsync(o =>
                        o.TimeStart >= StartDate && o.TimeStart <= EndDate);

                    OrdersCount = orders.Count();
                    TotalRevenue = orders.Sum(o => o.Cost ?? 0);
                    AverageCheck = OrdersCount > 0 ? TotalRevenue / OrdersCount : 0;

                    var statusGroups = orders.GroupBy(o => o.Status ?? "Не указан")
                                            .Select(g => new StatusDistribution
                                            {
                                                Status = g.Key,
                                                Count = g.Count(),
                                                Percentage = OrdersCount > 0 ? (double)g.Count() / OrdersCount * 100 : 0
                                            });
                    StatusDistribution.Clear();
                    foreach (var item in statusGroups)
                        StatusDistribution.Add(item);

                    var deliveryGroups = orders.GroupBy(o => o.DeliveryTipe ?? "Не указан")
                                              .Select(g => new DeliveryTypeDistribution
                                              {
                                                  DeliveryType = g.Key,
                                                  Count = g.Count(),
                                                  Percentage = OrdersCount > 0 ? (double)g.Count() / OrdersCount * 100 : 0
                                              });
                    DeliveryTypeDistribution.Clear();
                    foreach (var item in deliveryGroups)
                        DeliveryTypeDistribution.Add(item);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки отчёта по заказам: {ex.Message}");
            }
        }

        private async void LoadCouriersReport()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var departures = await unitOfWork.Departures.FindAsync(d =>
                        d.TimeStart >= StartDate && d.TimeStart <= EndDate && d.Status == "Завершен");

                    var couriers = await unitOfWork.Couriers.GetAllAsync();

                    var report = new List<CourierReport>();

                    foreach (var courier in couriers)
                    {
                        var courierDepartures = departures.Where(d => d.CourierId == courier.Id).ToList();

                        int departuresCount = courierDepartures.Count;
                        int totalDistance = courierDepartures.Sum(d => d.Distance ?? 0);
                        decimal salary = courier.Salary ?? 0;

                        report.Add(new CourierReport
                        {
                            CourierId = courier.Id,
                            CourierName = courier.Name,
                            DeparturesCount = departuresCount,
                            TotalDistance = totalDistance,
                            Salary = salary
                        });
                    }

                    CourierReports.Clear();
                    foreach (var item in report.OrderByDescending(r => r.DeparturesCount))
                        CourierReports.Add(item);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки отчёта по курьерам: {ex.Message}");
            }
        }

        private async void LoadClientsReport()
        {
            try
            {
                using (var unitOfWork = new UnitOfWork())
                {
                    var orders = await unitOfWork.Orders.FindAsync(o =>
                        o.TimeStart >= StartDate && o.TimeStart <= EndDate);

                    var clients = await unitOfWork.Clients.GetAllAsync();

                    var report = new List<ClientReport>();

                    foreach (var client in clients)
                    {
                        var clientOrders = orders.Where(o => o.ClientId == client.Id).ToList();

                        int ordersCount = clientOrders.Count;
                        decimal totalSpent = clientOrders.Sum(o => o.Cost ?? 0);

                        report.Add(new ClientReport
                        {
                            ClientId = client.Id,
                            ClientName = client.Name ?? client.Login,
                            OrdersCount = ordersCount,
                            TotalSpent = totalSpent,
                            Discount = client.Discount ?? 0
                        });
                    }

                    ClientReports.Clear();
                    foreach (var item in report.OrderByDescending(r => r.OrdersCount).Take(10))
                        ClientReports.Add(item);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка загрузки отчёта по клиентам: {ex.Message}");
            }
        }

        private void ExportReport(string reportType)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "CSV файлы (*.csv)|*.csv|Excel файлы (*.xlsx)|*.xlsx";
                saveDialog.FileName = $"{reportType}_Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (saveDialog.ShowDialog() == true)
                {
                    StringBuilder csv = new StringBuilder();

                    switch (reportType)
                    {
                        case "Orders":
                            csv.AppendLine("Показатель;Значение");
                            csv.AppendLine($"Количество заказов;{OrdersCount}");
                            csv.AppendLine($"Общая выручка;{TotalRevenue}");
                            csv.AppendLine($"Средний чек;{AverageCheck:F2}");
                            csv.AppendLine();

                            csv.AppendLine("Распределение по статусам");
                            csv.AppendLine("Статус;Количество;%");
                            foreach (var item in StatusDistribution)
                                csv.AppendLine($"{EscapeCsv(item.Status)};{item.Count};{item.Percentage:F1}%");
                            csv.AppendLine();

                            csv.AppendLine("Распределение по типам доставки");
                            csv.AppendLine("Тип доставки;Количество;%");
                            foreach (var item in DeliveryTypeDistribution)
                                csv.AppendLine($"{EscapeCsv(item.DeliveryType)};{item.Count};{item.Percentage:F1}%");
                            break;

                        case "Couriers":
                            csv.AppendLine("Курьер;Количество выездов;Общий пробег;Зарплата");
                            foreach (var item in CourierReports)
                                csv.AppendLine($"{EscapeCsv(item.CourierName)};{item.DeparturesCount};{item.TotalDistance};{item.Salary}");
                            break;

                        case "Clients":
                            csv.AppendLine("Клиент;Количество заказов;Общая сумма;Скидка %");
                            foreach (var item in ClientReports)
                                csv.AppendLine($"{EscapeCsv(item.ClientName)};{item.OrdersCount};{item.TotalSpent};{item.Discount}%");
                            break;
                    }

                    File.WriteAllText(saveDialog.FileName, csv.ToString(), Encoding.UTF8);

                    System.Windows.MessageBox.Show($"Отчёт экспортирован в файл:\n{saveDialog.FileName}",
                        "Успех", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Ошибка экспорта: {ex.Message}", "Ошибка",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private string EscapeCsv(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";

            if (value.Contains(";") || value.Contains("\"") || value.Contains("\n"))
            {
                return $"\"{value.Replace("\"", "\"\"")}\"";
            }
            return value;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class StatusDistribution
    {
        public string Status { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class DeliveryTypeDistribution
    {
        public string DeliveryType { get; set; }
        public int Count { get; set; }
        public double Percentage { get; set; }
    }

    public class CourierReport
    {
        public int CourierId { get; set; }
        public string CourierName { get; set; }
        public int DeparturesCount { get; set; }
        public int TotalDistance { get; set; }
        public decimal Salary { get; set; }
    }

    public class ClientReport
    {
        public int ClientId { get; set; }
        public string ClientName { get; set; }
        public int OrdersCount { get; set; }
        public decimal TotalSpent { get; set; }
        public int Discount { get; set; }
    }
}