using DS0.Repositories;
using DS0.Services;
using DS0.Views;
using DS0.ViewModels;
using System.Windows;

namespace DS0
{
    public partial class App : Application
    {
        private IUnitOfWork _unitOfWork;
        private IWindowService _windowService;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            _unitOfWork = new UnitOfWork();
            _windowService = new WindowService();

            var viewModel = new LoginViewModel(_unitOfWork, _windowService);

            var loginWindow = new LoginWindow(viewModel);

            ShutdownMode = ShutdownMode.OnExplicitShutdown;

            if (loginWindow.ShowDialog() == true)
            {
                ShutdownMode = ShutdownMode.OnMainWindowClose;
            }
            else
            {
                Shutdown();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            _unitOfWork?.Dispose();
            base.OnExit(e);
        }
    }
}