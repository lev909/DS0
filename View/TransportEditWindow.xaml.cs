using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class TransportEditWindow : Window
    {
        public TransportEditWindow(IUnitOfWork unitOfWork, Transport transport = null)
        {
            InitializeComponent();

            var viewModel = new TransportEditViewModel(unitOfWork, transport);

            viewModel.DialogResultChanged += (result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = viewModel;
            Loaded += async (s, e) => await viewModel.InitializeAsync();
        }
    }
}