using System.Configuration;
using System.Data;
using System.Windows;

namespace test_4_1IS
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            SimpleAPI api = new SimpleAPI();
            api.Start();
        }
    }

}
