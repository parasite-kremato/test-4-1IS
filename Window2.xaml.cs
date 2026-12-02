using System.Windows;

namespace test_4_1IS
{
    public partial class Window2 : Window
    {
        public Window2()
        {
            InitializeComponent();

            // Тестовые данные для таблицы поездок
            var trips = new[]
            {
                new { ID = 1, Водитель = "Иванов", Клиент = "Ромашка", Стоимость = 15000 },
                new { ID = 2, Водитель = "Петров", Клиент = "Вектор", Стоимость = 20000 }
            };
            dataGridTrips.ItemsSource = trips;
        }

        // Кнопка "Назад" в админку
        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is Window1)
                {
                    window.Show();
                    break;
                }
            }
            this.Close();
        }
    }
}