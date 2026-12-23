using Marketplace.Wpf.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class ProductsView : UserControl
    {
        public ProductsView()
        {
            InitializeComponent();
            DataContextChanged += (_, e) =>
            {
                if (e.NewValue is ProductListViewModel viewModel)
                {
                    viewModel.ShowFormDialog = ShowForm;
                }
            };
        }

        private bool? ShowForm(ProductFormViewModel form)
        {
            var window = new ProductFormWindow(form) { Owner = Window.GetWindow(this) };
            return window.ShowDialog();
        }
    }
}
