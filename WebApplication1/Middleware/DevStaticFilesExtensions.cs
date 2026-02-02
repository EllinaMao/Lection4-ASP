using Microsoft.Extensions.FileProviders;

namespace WebApplication1.Middleware
{
    public static class DevStaticFilesExtensions
    {
        public static IApplicationBuilder UseDevStaticFiles(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(
                        Path.Combine(env.ContentRootPath, "wwwroot")), 
                    RequestPath = ""
                });
            }

            return app;
        }
    }
}