using DS0.Models;
using DS0.Repositories;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class ClientEditWindow : Window
    {
        public ClientEditWindow(IUnitOfWork unitOfWork, Client client = null)
        {
            InitializeComponent();

            var viewModel = new ClientEditViewModel(unitOfWork, client);

            viewModel.DialogResultChanged += (result) =>
            {
                DialogResult = result;
                Close();
            };

            DataContext = viewModel;
        }

        public Client GetClient()
        {
            if (DataContext is ClientEditViewModel viewModel)
                return viewModel.GetClient();
            return null;
        }
    }
}