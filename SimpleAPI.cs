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
            // Блок 1: База данных
            using var c = new SqliteConnection("Data Source=app.db");
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS users (id INTEGER PRIMARY KEY, login TEXT, role TEXT);
                CREATE TABLE IF NOT EXISTS routes (id INTEGER PRIMARY KEY, city_from TEXT, city_to TEXT, distance INTEGER);
                INSERT OR IGNORE INTO users VALUES (1,'admin','admin'),(2,'user','user');
                INSERT OR IGNORE INTO routes VALUES (1,'Москва','Санкт-Петербург',710),
                                                    (2,'Москва','Казань',820),
                                                    (3,'Санкт-Петербург','Псков',290);";
            cmd.ExecuteNonQuery();

            // Блок 2: Сервер
            var listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();

            // Блок 3: Обработка запросов
            Task.Run(() =>
            {
                while (true)
                {
                    var ctx = listener.GetContext();
                    string p = ctx.Request.Url.AbsolutePath;

                    string json = p == "/users" ? Q("SELECT * FROM users")
                                : p == "/routes" ? Q("SELECT * FROM routes")
                                : "{\"message\":\"API работает\"}";

                    byte[] b = Encoding.UTF8.GetBytes(json);
                    ctx.Response.ContentType = "application/json; charset=utf-8"; // ВАЖНО: без этого будут кракозябры
                    ctx.Response.OutputStream.Write(b, 0, b.Length);
                    ctx.Response.Close();
                }
            });
        }

        // Блок 4: Чтение и конвертация в JSON
        static string Q(string sql)
        {
            var rows = new List<Dictionary<string, object>>();
            using var c = new SqliteConnection("Data Source=app.db");
            c.Open();
            var cmd = c.CreateCommand();
            cmd.CommandText = sql;

            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                var row = new Dictionary<string, object>();
                for (int i = 0; i < r.FieldCount; i++)
                    row[r.GetName(i)] = r.GetValue(i);
                rows.Add(row);
            }
            return JsonSerializer.Serialize(rows);
        }
    }
}