using System;
using System.Collections.Generic;
using System.Text;
using Marketplace.Common.BusinessModels;

namespace Marketplace.Wpf.ViewModels
{
    public class AdministratorPageViewModel : ViewModelBase
    {
        private Administrator _administrator;
        public Administrator Administrator
        {
            get => _administrator;
            set
            {
                _administrator = value;
                OnPropertyChanged(nameof(Administrator));
            }
        }
    }
}
