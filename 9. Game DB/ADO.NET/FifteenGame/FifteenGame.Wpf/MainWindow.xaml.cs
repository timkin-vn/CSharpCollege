using FifteenGame.Common.BusinessModels;
using FifteenGame.Wpf.ViewModels;
using FifteenGame.Wpf.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FifteenGame.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext;

        public MainWindow()
        {
            InitializeComponent();
            var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
            timer.Tick += (sender, args) => ViewModel.UpdateCountdown();
            Closed += (sender, args) => timer.Stop();
            timer.Start();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            var direction = (MoveDirection)((FrameworkElement)sender).Tag;
            TryGameAction(() => ViewModel.MakeMove(direction, OnGameFinished));
        }

        private void OnGameFinished()
        {
            if (MessageBox.Show(ViewModel.Status + " Повторить?", "Игра завершена", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }

        private void NewGame_Click(object sender, RoutedEventArgs e)
        {
            TryGameAction(ViewModel.Initialize);
        }

        private void History_Click(object sender, RoutedEventArgs e)
        {
            TryGameAction(() =>
            {
                var list = new ListBox { ItemsSource = ViewModel.GetHistory(), DisplayMemberPath = "Summary", Margin = new Thickness(8) };
                var open = new Button { Content = "Открыть", Margin = new Thickness(8) };
                var panel = new DockPanel();
                DockPanel.SetDock(open, Dock.Bottom);
                panel.Children.Add(open);
                panel.Children.Add(list);
                var dialog = new Window { Owner = this, Title = "Сохранённые игры", Width = 480, Height = 340, Content = panel };
                open.Click += (s, args) =>
                {
                    if (list.SelectedItem == null) return;
                    ViewModel.Restore((MainWindowViewModel.SavedGame)list.SelectedItem);
                    dialog.Close();
                };
                dialog.ShowDialog();
            });
        }

        private void TryGameAction(Action action)
        {
            try { action(); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Ошибка операции", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var dialog = new UserLoginWindow();
            dialog.ViewModel.MainViewModel = ViewModel;
            dialog.ShowDialog();
        }
    }
}
