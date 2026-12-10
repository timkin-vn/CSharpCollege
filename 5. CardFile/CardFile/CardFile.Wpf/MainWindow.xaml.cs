using CardFile.Wpf.ViewModels;
using CardFile.Wpf.Views;
using Microsoft.Win32;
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

namespace CardFile.Wpf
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

        private void FileOpenMenuItem_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Текстовые файлы картотеки|*.txt|Файлы CSV|*.csv|Двочиные файлы картотеки|*.cardbin" +
                    "|XML-файлы картотеки|*.cardxml|JSON-файлы картотеки|*.cardjson|ZIP-файлы картотеки|*.cardzip",
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                ViewModel.OpenFromFile(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FileSaveMenuItem_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(ViewModel.FileName))
            {
                DoSaveAs();
            }
            else
            {
                try
                {
                    ViewModel.SaveToFile();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void FileSaveAsMenuItem_Click(object sender, RoutedEventArgs e)
        {
            DoSaveAs();
        }

        private void DoSaveAs()
        {
            var dialog = new SaveFileDialog
            {
                Filter = "Текстовые файлы картотеки|*.txt|Файлы CSV|*.csv|Двочиные файлы картотеки|*.cardbin" +
                    "|XML-файлы картотеки|*.cardxml|JSON-файлы картотеки|*.cardjson|ZIP-файлы картотеки|*.cardzip",
            };

            if (dialog.ShowDialog() != true)
            {
                return;
            }

            try
            {
                ViewModel.SaveToFile(dialog.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FileExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void CreateCardButton_Click(object sender, RoutedEventArgs e)
        {
            var card = ViewModel.GetNewCard();
            var window = new CardEditWindow();
            window.ViewModel.LoadViewModel(card);
            if (window.ShowDialog() != true)
            {
                return;
            }

            ViewModel.SaveNewCard(window.ViewModel);
        }

        private void EditCardButton_Click(object sender, RoutedEventArgs e)
        {
            var card = ViewModel.GetSelectedCard();
            if (card == null)
            {
                return;
            }

            var window = new CardEditWindow();
            window.ViewModel.LoadViewModel(card);
            if (window.ShowDialog() != true)
            {
                return;
            }

            ViewModel.SaveEditedCard(window.ViewModel);
            CollectionViewSource.GetDefaultView(ViewModel.Cards).Refresh();
        }

        private void DeleteCardButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.DeleteSelectedCard();
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            var query = SearchBox.Text.Trim();
            var view = CollectionViewSource.GetDefaultView(ViewModel.Cards);
            view.Filter = item =>
            {
                var card = (CardViewModel)item;
                return new[] { card.InventoryNumber, card.DeviceModel, card.Manufacturer, card.Fio }
                    .Any(value => (value ?? "").IndexOf(query, StringComparison.CurrentCultureIgnoreCase) >= 0);
            };
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ViewModel.WindowLoaded();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ViewModel.SelectionChanged();
        }
    }
}
