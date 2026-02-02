using WebApplication1.Middleware;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseDevStaticFiles(app.Environment);

if (app.Environment.IsDevelopment())
{
    app.Use(async (context, next) =>
    {
        Console.WriteLine($"[DEV DETAILED] {context.Request.Path}");
        await next.Invoke();
    });
}
else
{
    app.Use(async (context, next) =>
    {
        Console.WriteLine($"[BASIC LOG] {context.Request.Path}");
        await next.Invoke();
    });
}


app.Map("/dev-files", appBuilding =>
{
    appBuilding.UseMiddleware<AccesDeniedMiddleware>();
    appBuilding.UseMiddleware<GetStaticFilesMiddleware>();
});

app.Run();


