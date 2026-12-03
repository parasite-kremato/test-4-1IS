using System.Windows;

namespace test_4_1IS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
         
        }

        private void login_click(object sender, RoutedEventArgs e)
        {
            string login = username.Text;
            string pass = password.Password;

            // Проверяем, кто зашел, и передаем роль дальше
            if (login == "admin" && pass == "123123")
            {
                Window1 adminWindow = new ("admin");
                adminWindow.Show();
                this.Close();
            }
            else if (login == "user" && pass == "123123")
            {
                Window1 userWindow = new ("user");
                userWindow.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль");
            }
        }
    }
}