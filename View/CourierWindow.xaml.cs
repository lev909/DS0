using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0.Views
{
    public partial class CourierWindow : Window
    {
        public CourierWindow()
        {
            InitializeComponent();
        }

        public CourierWindow(IUnitOfWork unitOfWork, UserSession userSession)
        {
            InitializeComponent();
            DataContext = new CourierViewModel(unitOfWork, userSession);
        }
    }
}