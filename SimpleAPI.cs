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
                      // Создание таблиц по отдельности, чтобы SQLite не ругался
            var cmdCreate1 = c.CreateCommand();
            cmdCreate1.CommandText = "create table if not exists users (id integer primary key, login text, role text);";
            cmdCreate1.ExecuteNonQuery();

            var cmdCreate2 = c.CreateCommand();
            cmdCreate2.CommandText = "create table if not exists routes (id integer primary key, city_from text, city_to text, distance integer);";
            cmdCreate2.ExecuteNonQuery();

            // Заполнение данными
            var cmdInsert = c.CreateCommand();
            cmdInsert.CommandText = @"
    insert or ignore into users values (1, 'admin', 'admin'), (2, 'user', 'user');
    insert or ignore into routes values (1, 'Москва', 'Казань', '2000'), (2, 'Москва', 'Санкт-Петербург', '820'), (3, 'Москва', 'Кострома', '1000');
";
            cmdInsert.ExecuteNonQuery();

            // НАСТРОЙКА И ЗАПУСК СЕРВЕРА
            var listener = new HttpListener(); // это приемник запросов
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();

            // ОБРАБОТКА ЗАПРОСОВ НА ФОНЕ. task.run выносит уикл в отдельный поток, чтобы не мешало
            Task.Run(() =>
            {
                while (true)
                { // бесконечный цикл, чтобы сервер  работал всегда
                    var ctx = listener.GetContext(); // заморозка кода пока не пришлют запрос 
                    string p = ctx.Request.Url.AbsolutePath; // достает путь из url 
                                                             // если users или routes зовет Q, в другом случае отдает заглушку
                    string json = p == "/users" ? Q("select * from users") : p == "/routes" ? Q("select * from routes") : "{\"message\":\"API работает\"}";
                    byte[] b = Encoding.UTF8.GetBytes(json); // перевод json в байты 
                    ctx.Response.ContentType = "application/json; charset=utf-8"; // указание на это клиенту
                    ctx.Response.OutputStream.Write(b, 0, b.Length); //запись байтов 
                    ctx.Response.Close(); //закрывает ответ. ожидание следующего запроса
                }

            });
        }

        // ЧТЕНИЕ БД и конвертация ее в JSON (запрос возвращает готовую json строку)
        static string Q(string sql)
        {
            var rows = new List<Dictionary<string, object>>(); // создание списка, где каждый элемент - строка из базы в виде словаря
            using var c = new SqliteConnection("Data Source=app.db"); //новое соединение
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = sql; // подставляется sql, который передался в метод
            using var r = cmd.ExecuteReader(); // выполняется запрос и получается читатель строк

            while (r.Read()) // читает базу, пока не закончится
            {
                var row = new Dictionary<string, object>(); // словарь для одной строки
                // перебирает все колонки в текущей строке
                for (int i = 0; i < r.FieldCount; i++)
                    row[r.GetName(i)] = r.GetValue(i); // записывает в словарь
                rows.Add(row); //добавление готовой строки в общий список
            }
            return JsonSerializer.Serialize(rows); // прекращение списка словарей в текст JSON и возвращение
        }

    }
}