using System;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace test_4_1IS
{
    public class SimpleAPI
    {
        public void Start()
        {
            // создание локального веб-сервера по порту 8080
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:8080/");
            listener.Start();
            Console.WriteLine("API запущено.");

            Task.Run(() =>
            {
                while (true)
                {
                    var context = listener.GetContext();
                    var response = context.Response;
                    string path = context.Request.Url.AbsolutePath;
                    string json = "";

                    // эндпоинт 1: список пользователей (пароли скрыты - обработка данных)
                    if (path == "/users")
                    {
                        json = "[{\"id\":1,\"login\":\"admin\",\"role\":\"admin\"}," +
                               "{\"id\":2,\"login\":\"user\",\"role\":\"user\"}]";
                    }
                    // эндпоинт 2: список маршрутов
                    else if (path == "/routes")
                    {
                        json = "[{\"id\":1,\"from\":\"Москва\",\"to\":\"Санкт-Петербург\",\"distance\":710}," +
                               "{\"id\":2,\"from\":\"Москва\",\"to\":\"Казань\",\"distance\":820}," +
                               "{\"id\":3,\"from\":\"Санкт-Петербург\",\"to\":\"Псков\",\"distance\":290}]";
                    }
                    // эндпоинт 3: корень (главная)
                    else
                    {
                        json = "{\"message\":\"API работает. Пути: /users, /routes\"}";
                    }

                    // отправление ответа
                    byte[] buffer = Encoding.UTF8.GetBytes(json);
                    response.ContentType = "application/json";
                    response.ContentLength64 = buffer.Length;
                    response.OutputStream.Write(buffer, 0, buffer.Length);
                    response.Close();
                }
            });
        }
    }
}