namespace WebApplication1.Middleware
{
    /* Создайте Minimal API, который:
 
1) Проверяет текущее окружение (Development, Staging, Production) с использованием IWebHostEnvironment.
2) В режиме Development: Возвращает список всех файлов из статической папки /wwwroot/dev-files. Включает более подробный лог (например, обрабатывает больше деталей запроса).
3) В режиме Production: Ограничивает доступ к списку файлов и возвращает сообщение: "Эта операция недоступна в продакшене". Логирует только базовую информацию.
4) Если приложение запущено в Staging, возвращает: "Окружение в режиме тестирования, доступ ограничен".*/
    public class AccesDeniedMiddleware
    {
        readonly RequestDelegate _next;
        IWebHostEnvironment _env;
        public AccesDeniedMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }
        public async Task InvokeAsync(HttpContext context)
        {

            if (_env.IsProduction())
            {
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.StatusCode = 403;
                await context.Response.WriteAsync("This operation is not available in production.");
            }
            else if (_env.IsStaging())
            {
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.StatusCode = 200;
                await context.Response.WriteAsync("Staging environment, access is restricted.");
            }
            else//development
            {
                await _next(context);
            }
        }
    }
}
