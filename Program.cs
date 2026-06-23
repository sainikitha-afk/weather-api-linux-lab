var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Weather API Running");

app.MapGet("/weather", () =>
{
    return new
    {
        City = "Chennai",
        Temperature = 34,
        Condition = "Sunny"
    };
});

app.Run("http://0.0.0.0:5000");