using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace test_4_1IS
{
    public static class SimpleAPI
    {
        public static void Start()
        {
            // ПОДГОТОВКА БАЗЫ ДАННЫХ. (using var автоматически закроет соединение после выхода из метода)
            using var c = new SqliteConnection("Data Source=app.db");
            c.Open(); // открытие соединения с файлом БД
            var cmd = c.CreateCommand(); // создание команды для отправки SQL 
            cmd.CommandText = @"
create table if not exists users (id integer primary key, login text, role text);
create table if not exists routes (id integer primary, city_from text, city_to text,distance text);
insert or into users values (1, 'admin', 'admin'), (2, 'user', 'user');
insert or into routes values (1, ' Москва', 'Казань'), (2, ' Москва', 'Санкт-Петербург'), (3, ' Москва', 'Кострома');
";
            cmd.ExecuteNonQuery(); // выполнение скрипта

    }
}