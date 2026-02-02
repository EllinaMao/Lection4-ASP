namespace WebApplication1.Middleware
{
    public class RoutingMiddleware
    {
        readonly RequestDelegate next;
        public RoutingMiddleware(RequestDelegate next)
        {
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            string path = context.Request.Path;
            if (path == "/")
            {
                await context.Response.WriteAsync("Home Page");
            }
            else if (path == "/dev-files")
            {
                await context.Response.WriteAsync("About Page");
            }

            else
            {
                context.Response.StatusCode = 404;
            }
        }
    }
}
