using DS0.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace DS0.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow(LoginViewModel viewModel)
        {
            InitializeComponent();

            DataContext = viewModel;

            viewModel.PasswordClearRequested += () =>
            {
                PasswordBox.Password = string.Empty;
            };

            PasswordBox.PasswordChanged += (s, e) =>
            {
                viewModel.Password = PasswordBox.Password;
            };
        }
    }
}