using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class TransportTypeEditWindow : Window
    {
        public TransportTypeEditWindow(IUnitOfWork unitOfWork, TransportTipe transportType = null)
        {
            InitializeComponent();

            var viewModel = new TransportTypeEditViewModel(unitOfWork, transportType);

            viewModel.DialogResultChanged += (result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = viewModel;
        }

        public TransportTipe GetTransportType()
        {
            if (DataContext is TransportTypeEditViewModel viewModel)
                return viewModel.GetTransportType();
            return null;
        }
    }
}