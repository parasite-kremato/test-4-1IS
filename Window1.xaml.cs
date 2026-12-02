using System.Collections.Generic;
using System.Windows;

namespace test_4_1IS
{
    public partial class Window1 : Window
    {
        private List<User> usersList = new List<User>
        {
            new User { ID = 1, Логин = "admin", Роль = "admin", Заблокирован = 0 },
            new User { ID = 2, Логин = "user", Роль = "user", Заблокирован = 1 }
        };

        public Window1()
        {
            InitializeComponent();
            dataGridUsers.ItemsSource = usersList;
        }

        public Window1(string role) : this()
        {
            // Скрываем админские элементы для обычного пользователя
            if (role != "admin")
            {
                btnUnblock.Visibility = Visibility.Collapsed;
                dataGridUsers.Visibility = Visibility.Collapsed;

                // Открываем окно с поездками
                Window2 tripsWindow = new Window2();
                tripsWindow.Show();

                // ВАЖНО: Здесь нужен Hide(), а не Close(), 
                // иначе при закрытии Window1 возникнет ошибка
                this.Hide();
            }
        }

        private void btnGoToTrips_Click(object sender, RoutedEventArgs e)
        {
            Window2 tripsWindow = new Window2();
            tripsWindow.Show();
            this.Hide();
        }

        private void btnUnblock_Click(object sender, RoutedEventArgs e)
        {
            User selected = dataGridUsers.SelectedItem as User;
            if (selected != null)
            {
                selected.Заблокирован = 0;
                dataGridUsers.Items.Refresh();
                MessageBox.Show("Пользователь разблокирован!");
            }
        }
    }

    public class User
    {
        public int ID { get; set; }
        public string Логин { get; set; }
        public string Роль { get; set; }
        public int Заблокирован { get; set; }
    }
}