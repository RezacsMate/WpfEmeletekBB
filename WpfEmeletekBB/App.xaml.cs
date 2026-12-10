using WpfEmeletekBB.ViewModel;
using System.Configuration;
using System.Data;
using System.Windows;

namespace WpfEmeletekBB
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {

            base.OnStartup(e);
            MainWindow mainWindow = new();
            mainWindow.DataContext = new EvlevatorViewModel();
            mainWindow.Show();
        }
        
    }
    

}
