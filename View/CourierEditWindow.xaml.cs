using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class CourierEditWindow : Window
    {
        public CourierEditWindow(IUnitOfWork unitOfWork, Courier courier = null)
        {
            InitializeComponent();

            var viewModel = new CourierEditViewModel(unitOfWork, courier);

            viewModel.DialogResultChanged += (result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = viewModel;
        }

        public Courier GetCourier()
        {
            if (DataContext is CourierEditViewModel viewModel)
                return viewModel.GetCourier();
            return null;
        }
    }
}