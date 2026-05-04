using DS0.Models;

namespace DS0.Services
{
    public interface IWindowService
    {
        void ShowMainWindow(UserSession session);
        void ShowCourierWindow(UserSession session);
        void ShowClientWindow(UserSession session);
        void CloseLoginWindow(bool dialogResult);
    }
}