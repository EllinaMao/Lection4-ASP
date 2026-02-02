using System.Text;


namespace WebApplication1.Middleware
{
    public class GetStaticFilesMiddleware
    {
        readonly RequestDelegate _next;
        IWebHostEnvironment _env;

        public GetStaticFilesMiddleware(RequestDelegate next, IWebHostEnvironment env)
        {
            _next = next;
            _env = env;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var targetPath = Path.Combine(_env.ContentRootPath, "wwwroot", "dev-files");

            if (Directory.Exists(targetPath))
            {
                var data = FileService.GetData(targetPath);
                context.Response.ContentType = "text/plain; charset=utf-8";
                await context.Response.WriteAsync(data);
            }
            else
            {
                context.Response.ContentType = "text/plain; charset=utf-8";
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync("Folder is missing");
            }
        }


    }
}
