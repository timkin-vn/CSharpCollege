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

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Логика взаимодействия для SelectDialog.xaml
    /// </summary>
    public partial class SelectDialog : Window
    {
        public SelectDialog()
        {
            InitializeComponent();
        }
        private void BankCardClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
        private void CashClick(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }
        private void CancelClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
