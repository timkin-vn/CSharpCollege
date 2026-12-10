using FifteenGame.Common.Infrastucture;
using FifteenGame.Wpf.Infrastructure;
using Ninject;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Net;
using System.Windows;

namespace FifteenGame.Wpf
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            CreateNinjectKernel();
        }

        private void CreateNinjectKernel()
        {
            NinjectKernel.Instance = new StandardKernel(new FifteenGameModule());
        }
    }
}
