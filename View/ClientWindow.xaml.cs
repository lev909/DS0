using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0.Views
{
    public partial class ClientWindow : Window
    {
        public ClientWindow()
        {
            InitializeComponent();
        }

        public ClientWindow(IUnitOfWork unitOfWork, UserSession userSession)
        {
            InitializeComponent();
            DataContext = new ClientViewModel(unitOfWork, userSession);
        }
    }
}