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
    /// Логика взаимодействия для Counter.xaml
    /// </summary>
    public partial class Counter : UserControl
    {
        public static DependencyProperty ValueProperty;
        static Counter()
        {
            ValueProperty = DependencyProperty.Register("Value", typeof(int), typeof(Counter),
                new FrameworkPropertyMetadata(0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));
        }
        public int Value
        {
            get => (int)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }
        public Counter()
        {
            InitializeComponent();
        }
        private void IncreaseClick(object sender, RoutedEventArgs e)
        {
            Value++;
        }
        private void DecreaseClick(object sender, RoutedEventArgs e)
        {
            Value--;
        }
    }
}
