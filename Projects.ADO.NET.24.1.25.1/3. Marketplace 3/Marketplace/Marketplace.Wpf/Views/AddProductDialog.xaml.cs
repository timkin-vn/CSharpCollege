using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Marketplace.Wpf.ViewModels;

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Логика взаимодействия для AddProductDialog.xaml
    /// </summary>
    public partial class AddProductDialog : Window
    {
        public AddProductDialog(AddProductViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }

        private void OKClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
        private void Close(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
