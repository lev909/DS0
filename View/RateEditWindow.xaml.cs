using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class RateEditWindow : Window
    {
        public RateEditWindow(IUnitOfWork unitOfWork, Rate rate = null)
        {
            InitializeComponent();

            var viewModel = new RateEditViewModel(unitOfWork, rate);

            viewModel.DialogResultChanged += (result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = viewModel;
        }

        public Rate GetRate()
        {
            if (DataContext is RateEditViewModel viewModel)
                return viewModel.GetRate();
            return null;
        }
    }
}