using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class CargoTypeEditWindow : Window
    {
        public CargoTypeEditWindow(IUnitOfWork unitOfWork, CargoTipe cargoType = null)
        {
            InitializeComponent();

            var viewModel = new CargoTypeEditViewModel(unitOfWork, cargoType);

            viewModel.DialogResultChanged += (result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = viewModel;
        }

        public CargoTipe GetCargoType()
        {
            if (DataContext is CargoTypeEditViewModel viewModel)
                return viewModel.GetCargoType();
            return null;
        }
    }
}