using System.Windows;

namespace Marketplace.Wpf.ViewServices
{
    public interface IDialogService
    {
        /// <summary>Модальное окно подтверждения (Да/Нет).</summary>
        bool Confirm(string message, string title = "Подтверждение");
    }

    public class DialogService : IDialogService
    {
        public bool Confirm(string message, string title = "Подтверждение")
        {
            var owner = Application.Current.Windows.OfType<Window>().FirstOrDefault(w => w.IsActive)
                ?? Application.Current.MainWindow;

            return MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning)
                == MessageBoxResult.Yes;
        }
    }
}
