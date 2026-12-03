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
                    ctx.Response.ContentType = "application/json; chsrset=utf-8"; // указание на это клиенту
                    ctx.Response.OutputStream.Write(b, 0, b.Length); //запись байтов 
                    ctx.Response.Close(); //закрывает ответ. ожидание следующего запроса
                }

            });
        }

        // 

    }
}