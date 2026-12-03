
using Backend.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddHttpClient<WebsiteScanner>(client =>
{
    client.Timeout = TimeSpan.FromSeconds(10);

    client.DefaultRequestHeaders.UserAgent.ParseAdd(
        "NHC-Digital-Operations-Hub/1.0"
    );
})
.ConfigurePrimaryHttpMessageHandler(() =>
    new HttpClientHandler
    {
        AllowAutoRedirect = false
    }
);

var app = builder.Build();

app.UseStaticFiles();

app.MapControllers();

app.Run();
