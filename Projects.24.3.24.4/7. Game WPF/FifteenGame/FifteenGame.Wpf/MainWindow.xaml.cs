using FifteenGame.Business.Models;
using FifteenGame.Wpf.ViewModels;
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
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;

            var grid = sender as Grid;
            if (grid == null) return;

            var cellViewModel = grid.DataContext as CellViewModel;
            if (cellViewModel == null) return;

            var mainViewModel = this.DataContext as MainWindowViewModel;
            if (mainViewModel != null)
            {
                mainViewModel.ClickCell(cellViewModel, () =>
                {
                    MessageBox.Show("ПОБЕДА! Все лампы успешно погашены!", "Выключи свет");
                });

                this.InvalidateVisual();
            }
        }


        private void OnGameFinished()
        {
            if (MessageBox.Show("Ира окончена. Повторить?", "Поздравляем!", MessageBoxButton.YesNo, MessageBoxImage.Information) == MessageBoxResult.Yes)
            {
                ViewModel.Initialize();
            }
        }
    }
}
