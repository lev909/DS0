using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DS0.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public MainViewModel Main { get; set; }
        public ReportsViewModel Reports { get; set; }

        public MainWindowViewModel()
        {
            Main = new MainViewModel();
            Reports = new ReportsViewModel();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}