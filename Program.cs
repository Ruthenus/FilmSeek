using Microsoft.AspNetCore.Http;
using static System.Net.WebRequestMethods;

namespace FilmSeek
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Створення WebApplicationBuilder — точки входу в додаток
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis?view=aspnetcore-10.0
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/webapplication?view=aspnetcore-10.0
            var builder = WebApplication.CreateBuilder(args);
            // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.builder.webapplication.createbuilder?view=aspnetcore-10.0

            // Будуємо кінцевий застосунок (після конфігурування сервісів)
            // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.builder.webapplicationbuilder.build?view=aspnetcore-10.0
            var app = builder.Build();

            // Додаємо підтримку файлів за промовчуванням (тобто index.html)
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files?view=aspnetcore-10.0#serve-default-documents
            app.UseDefaultFiles();

            // Додаємо проміжне ПЗ (middleware) для статичних файлів (wwwroot)
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/static-files?view=aspnetcore-10.0
            app.UseStaticFiles();

            // Реєструємо кінцеву точку GET /api/movie з автоматичним
            // зв'язуванням параметра title
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/parameter-binding?view=aspnetcore-10.0
            app.MapGet("/api/movie", async (string title) =>
            {
                // Перевірка на порожній параметр + повернення 400 Bad Request
                // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-10.0#results-helpers
                if (string.IsNullOrWhiteSpace(title))
                    return Results.BadRequest("Введіть назву фільму");


                // Створення HTTP-клієнта для виконання запитів до OMDb API
                // та отримання відповідей у вигляді JSON
                // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient?view=net-10.0
                using var client = new HttpClient();

                // Читання секретів з appsettings.json
                // (або User Secrets / Environment Variables)
                // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/configuration/?view=aspnetcore-10.0
                // https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0
                var apiKey = builder.Configuration["Omdb:ApiKey"];

                // URL для OMDb API з правильним екрануванням
                // https://learn.microsoft.com/en-us/dotnet/api/system.uri.escapedatastring?view=net-10.0
                var url = $"https://www.omdbapi.com/?apikey={apiKey}&" +
                $"t={Uri.EscapeDataString(title)}";

                try
                {
                    // Асинхронний GET-запит і отримання відповіді як рядок
                    // https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpclient.getstringasync?view=net-10.0
                    var json = await client.GetStringAsync(url);

                    // Повертаємо JSON з правильним Content-Type
                    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/responses?view=aspnetcore-10.0#results-content
                    return Results.Content(json, "application/json");
                }
                catch
                {
                    // Повертаємо 500 Internal Server Error з повідомленням
                    // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling-api?view=aspnetcore-10.0&tabs=minimal-apis
                    return Results.Problem("Помилка підключення до OMDb API");
                }
            });


            // Кастомний middleware для перехоплення помилки 404 Not Found
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/write?view=aspnetcore-10.0
            async static Task MyMiddleware(HttpContext context, Func<Task> next)
            {
                // Спочатку виконуємо всі наступні middleware
                await next();

                // Якщо сторінка не знайдена і ще нічого не відправлено клієнту
                if (context.Response.StatusCode == 404 &&
                    !context.Response.HasStarted)
                {
                    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpresponse.statuscode?view=aspnetcore-10.0
                    context.Response.StatusCode = 200;

                    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.httpresponse.contenttype?view=aspnetcore-10.0
                    context.Response.ContentType = "text/html; charset=utf-8";

                    // Відправляємо index.html замість 404 (SPA fallback)
                    // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.http.sendfileresponseextensions.sendfileasync?view=aspnetcore-10.0
                    await context.Response.SendFileAsync("wwwroot/index.html");
                }
            }


            // Реєстрація middleware в конвеєрі запитів
            // https://learn.microsoft.com/en-us/aspnet/core/fundamentals/middleware/?view=aspnetcore-10.0#use
            app.Use(MyMiddleware);

            // Запуск веб-сервера Kestrel
            // https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.builder.webapplication.run?view=aspnetcore-10.0
            app.Run();
        }
    }
}