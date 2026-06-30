using Newtonsoft.Json;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () =>
    JsonConvert.SerializeObject(new { app = "net-private-nuget", note = "NuGet.config declares an auth-required private feed (company-private)" }));

app.Run();
