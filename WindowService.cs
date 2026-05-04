using DS0.Models;
using DS0.Repositories;
using DS0.Views;
using System.Windows;

namespace DS0.Services
{
    public class WindowService : IWindowService
    {
        private Window _loginWindow;

        public WindowService()
        {
            _loginWindow = Application.Current.Windows.OfType<Window>()
                .FirstOrDefault(w => w is LoginWindow);

            if (_loginWindow == null)
            {
                Application.Current.Activated += (s, e) =>
                {
                    if (_loginWindow == null)
                    {
                        _loginWindow = Application.Current.Windows.OfType<Window>()
                            .FirstOrDefault(w => w is LoginWindow);
                    }
                };
            }
        }

        public void ShowMainWindow(UserSession session)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var window = new MainWindow();
                window.Show();
                Application.Current.MainWindow = window;
                CloseLoginWindow(true);
            });
        }

        public void ShowCourierWindow(UserSession session)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var unitOfWork = new UnitOfWork();
                var window = new CourierWindow(unitOfWork, session);
                window.Show();
                Application.Current.MainWindow = window;
                CloseLoginWindow(true);
            });
        }

        public void ShowClientWindow(UserSession session)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                var unitOfWork = new UnitOfWork();
                var window = new ClientWindow(unitOfWork, session);
                window.Show();
                Application.Current.MainWindow = window;
                CloseLoginWindow(true);
            });
        }

        public void CloseLoginWindow(bool dialogResult)
        {
            if (_loginWindow == null)
            {
                _loginWindow = Application.Current.Windows.OfType<Window>()
                    .FirstOrDefault(w => w is LoginWindow);
            }

            if (_loginWindow != null)
            {
                _loginWindow.DialogResult = dialogResult;
                _loginWindow.Close();
                _loginWindow = null;
            }
        }
    }
}