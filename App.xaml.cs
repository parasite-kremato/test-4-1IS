using System.Windows;

namespace test_4_1IS
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            SimpleAPI.Start();
        }
    }
}