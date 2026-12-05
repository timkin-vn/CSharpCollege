using Marketplace.Wpf.ViewModels;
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

namespace Marketplace.Wpf.Views
{
    /// <summary>
    /// Interaction logic for ClientLoginPage.xaml
    /// </summary>
    public partial class ClientLoginPage : UserControl
    {
        public ClientLoginPage(ClientLoginPageViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            viewModel.CreateNewClientQuestion += CreateNewClientQuestion;
        }

        public bool CreateNewClientQuestion()
        {
            return MessageBox.Show("Этого клиента нет в системе. Создать?", "Ошибка", MessageBoxButton.YesNo, MessageBoxImage.Question) == 
                MessageBoxResult.Yes;
        }
    }
}
