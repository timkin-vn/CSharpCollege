using CardFile.Wpf.ViewModels;
using System;
using System.Windows;

namespace CardFile.Wpf.Views
{
    public partial class CardEditWindow : Window
    {
        public CardViewModel ViewModel => (CardViewModel)DataContext;

        public CardEditWindow()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            ViewModel.FirstName = string.Empty;
            ViewModel.MiddleName = string.Empty;
            ViewModel.LastName = string.Empty;
            ViewModel.Department = string.Empty;
            ViewModel.Position = string.Empty;
            ViewModel.Salary = 0;
            ViewModel.BirthDate = DateTime.Today;
            ViewModel.EmploymentDate = DateTime.Today;
            ViewModel.DismissalDate = null;
            ViewModel.IsWorkingTillNow = true;
            ViewModel.Email = "12+";

            ViewModel.UpdateAll();
        }

        private void IsWorkingTillNowCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            ViewModel.IsWorkingTillNowChecked();
        }

        private void IsWorkingTillNowCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ViewModel.IsWorkingTillNowUnchecked();
        }
    }
}
