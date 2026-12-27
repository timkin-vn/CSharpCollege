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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Marketplace.Wpf.ViewModels;

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Логика взаимодействия для AdministratorLoginPage.xaml
    /// </summary>
    public partial class AdministratorLoginPage : UserControl
    {
        public AdministratorLoginPage(AdministratorLoginPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.UserNotFound += MessageQuestion;
        }

        private bool MessageQuestion() => MessageBox.Show("Этого администратора нет в системе. Создать?",
            "Ошибка", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
    }
}
