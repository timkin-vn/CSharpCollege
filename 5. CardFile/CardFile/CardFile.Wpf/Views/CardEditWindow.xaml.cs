using CardFile.Wpf.ViewModels;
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
using System.Windows.Shapes;

namespace CardFile.Wpf.Views
{
    /// <summary>
    /// Interaction logic for CardEditWindow.xaml
    /// </summary>
    public partial class CardEditWindow : Window
    {
        public CardViewModel ViewModel => (CardViewModel)DataContext;

        public CardEditWindow()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ViewModel.InventoryNumber) || string.IsNullOrWhiteSpace(ViewModel.LastName)
                || string.IsNullOrWhiteSpace(ViewModel.FirstName) || ViewModel.Cost < 0 || Validation.GetHasError(CostInput)
                || ViewModel.RetirementDate < ViewModel.PurchaseDate
                || new[] { ViewModel.LastName, ViewModel.FirstName, ViewModel.MiddleName }
                    .Any(name => name != null && name.IndexOfAny(new[] { ';', '\r', '\n' }) >= 0))
            {
                MessageBox.Show("Проверьте инвентарный номер, ФИО ответственного, стоимость и даты.");
                return;
            }
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void IsInServiceCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            ViewModel.IsInServiceChecked();
        }

        private void IsInServiceCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ViewModel.IsInServiceUnchecked();
        }
    }
}
