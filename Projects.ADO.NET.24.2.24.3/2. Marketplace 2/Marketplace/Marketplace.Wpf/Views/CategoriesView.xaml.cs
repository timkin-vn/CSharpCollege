using Marketplace.Wpf.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Marketplace.Wpf.Views
{
    public partial class CategoriesView : UserControl
    {
        public CategoriesView()
        {
            InitializeComponent();
            DataContextChanged += (_, e) =>
            {
                if (e.NewValue is CategoryListViewModel viewModel)
                {
                    viewModel.ShowFormDialog = ShowForm;
                }
            };
        }

        private bool? ShowForm(CategoryFormViewModel form)
        {
            var window = new CategoryFormWindow(form) { Owner = Window.GetWindow(this) };
            return window.ShowDialog();
        }
    }
}
