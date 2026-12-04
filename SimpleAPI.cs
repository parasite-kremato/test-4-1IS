using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO; // Добавили для чтения тела запроса (Body)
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
            // 1. ПОДГОТОВКА БАЗЫ (создание таблиц и первичных данных)
            using (var c = new SqliteConnection("Data Source=app.db"))
            {
                c.Open(); // открытие соединения с файлом БД
                var cmd = c.CreateCommand();
                // Выполняем все команды создания разом, разбив точкой с запятой (SQLite это позволяет в ExecuteNonQuery)
                // Обрати внимание: добавили AUTOINCREMENT, чтобы новые маршруты получали свой ID
                cmd.CommandText = @"
                    create table if not exists users (id integer primary key, login text, role text);
                    create table if not exists routes (id integer primary key autoincrement, city_from text, city_to text, distance integer);
                    insert or ignore into users values (1, 'admin', 'admin'), (2, 'user', 'user');
                    insert or ignore into routes values (1, 'Москва', 'Казань', 2000), (2, 'Москва', 'Санкт-Петербург', 820), (3, 'Москва', 'Кострома', 1000);
                ";
                cmd.ExecuteNonQuery();
            }

            // 2. НАСТРОЙКА И ЗАПУСК СЕРВЕРА
            var listener = new HttpListener(); // это приемник запросов
            listener.Prefixes.Add("http://localhost:8081/");
            listener.Start();

            // ОБРАБОТКА ЗАПРОСОВ НА ФОНЕ. task.run выносит цикл в отдельный поток, чтобы не мешало
            Task.Run(() =>
            {
                while (true) // бесконечный цикл, чтобы сервер работал всегда
                {
                    var ctx = listener.GetContext(); // заморозка кода пока не пришлют запрос 
                    string path = ctx.Request.Url.AbsolutePath; // достает путь из url 
                    string method = ctx.Request.HttpMethod; // получаем метод (GET, POST, PUT, DELETE)
                    string json = "";

                    try
                    {
                        // Читаем тело запроса (Body), если оно есть (для POST, PUT, DELETE)
                        string body = new StreamReader(ctx.Request.InputStream).ReadToEnd();
                        var data = string.IsNullOrEmpty(body) ? null : JsonSerializer.Deserialize<Dictionary<string, object>>(body);

                        // ЛОГИКА ДЛЯ /users (твой старый код)
                        if (path == "/users" && method == "GET")
                        {
                            json = Q("select * from users");
                        }
                        // ЛОГИКА ДЛЯ /routes (CRUD)
                        else if (path == "/routes")
                        {
                            // ЧТЕНИЕ (GET)
                            if (method == "GET")
                            {
                                json = Q("select * from routes");
                            }
                            // ДОБАВЛЕНИЕ (POST)
                            else if (method == "POST")
                            {
                                Execute($"insert into routes (city_from, city_to, distance) values ('{data["city_from"]}', '{data["city_to"]}', {data["distance"]})");
                                json = "{\"status\":\"Добавлено\"}";
                            }
                            // РЕДАКТИРОВАНИЕ (PUT)
                            else if (method == "PUT")
                            {
                                Execute($"update routes set city_to='{data["city_to"]}', distance={data["distance"]} where id={data["id"]}");
                                json = "{\"status\":\"Обновлено\"}";
                            }
                            // УДАЛЕНИЕ (DELETE)
                            else if (method == "DELETE")
                            {
                                Execute($"delete from routes where id={data["id"]}");
                                json = "{\"status\":\"Удалено\"}";
                            }
                        }
                        // Заглушка для остальных путей
                        else
                        {
                            json = "{\"message\":\"API работает\"}";
                        }
                    }
                    catch (Exception ex)
                    {
                        // Если клиент прислал кривой JSON или что-то сломалось
                        json = $"{{\"error\":\"{ex.Message}\"}}";
                    }

                    // Отправка ответа
                    byte[] b = Encoding.UTF8.GetBytes(json); // перевод json в байты 
                    ctx.Response.ContentType = "application/json; charset=utf-8"; // указание на это клиенту
                    ctx.Response.OutputStream.Write(b, 0, b.Length); // запись байтов 
                    ctx.Response.Close(); // закрывает ответ. ожидание следующего запроса
                }
            });
        }

        // Выполнение изменений (INSERT, UPDATE, DELETE)
        static void Execute(string sql)
        {
            using var c = new SqliteConnection("Data Source=app.db"); // новое соединение
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = sql;
            cmd.ExecuteNonQuery(); // выполняем запрос
        }

        // ЧТЕНИЕ БД и конвертация ее в JSON (запрос возвращает готовую json строку)
        static string Q(string sql)
        {
            var rows = new List<Dictionary<string, object>>(); // создание списка, где каждый элемент - строка из базы в виде словаря
            using var c = new SqliteConnection("Data Source=app.db"); // новое соединение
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
                rows.Add(row); // добавление готовой строки в общий список
            }
            return JsonSerializer.Serialize(rows); // превращение списка словарей в текст JSON и возвращение
        }
    }
}