using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using LabSemana3.Repositories;
using LabSemana3.ViewModels;
using LabSemana3.Views;

namespace LabSemana3
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IContactoRepository repo = new ContactoJsonRepository();
            var viewModel = new ContactoViewModel(repo);

            var mainWindow = new MainWindow
            {
                DataContext = viewModel
            };

            mainWindow.Show();
        }
    }
}