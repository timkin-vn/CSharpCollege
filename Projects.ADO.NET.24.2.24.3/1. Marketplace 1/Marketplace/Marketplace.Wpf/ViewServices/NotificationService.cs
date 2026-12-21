using Marketplace.Wpf.ViewModels;
using System.Windows.Threading;

namespace Marketplace.Wpf.ViewServices
{
    public interface INotificationService
    {
        void Success(string message);

        void Error(string message);
    }

    /// <summary>Всплывающие уведомления об успехе и ошибках. Отображаются в AdminWindow.</summary>
    public class NotificationService : ViewModelBase, INotificationService
    {
        private readonly DispatcherTimer _timer;

        private string _message = string.Empty;

        private bool _isVisible;

        private bool _isError;

        public NotificationService()
        {
            _timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) };
            _timer.Tick += (_, _) =>
            {
                _timer.Stop();
                IsVisible = false;
            };
        }

        public string Message
        {
            get => _message;
            private set => SetProperty(ref _message, value);
        }

        public bool IsVisible
        {
            get => _isVisible;
            private set => SetProperty(ref _isVisible, value);
        }

        public bool IsError
        {
            get => _isError;
            private set => SetProperty(ref _isError, value);
        }

        public void Success(string message) => Show(message, false);

        public void Error(string message) => Show(message, true);

        private void Show(string message, bool isError)
        {
            _timer.Stop();
            Message = message;
            IsError = isError;
            IsVisible = true;
            _timer.Start();
        }
    }
}
