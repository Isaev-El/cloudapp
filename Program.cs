var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Главная страница
app.MapGet("/", () => "Cloud App is Running on .NET 10!");

// Healthcheck — для проверки что сервис жив
app.MapGet("/health", () => Results.Ok(new { status = "healthy", time = DateTime.UtcNow }));

// Тест подключения к PostgreSQL (заполним позже, когда поднимем БД)
app.MapGet("/db-test", async () =>
{
    var connStr = Environment.GetEnvironmentVariable("DB_CONNECTION");
    if (string.IsNullOrEmpty(connStr))
        return Results.Problem("DB_CONNECTION env variable not set");

    try
    {
        await using var conn = new Npgsql.NpgsqlConnection(connStr);
        await conn.OpenAsync();
        await using var cmd = new Npgsql.NpgsqlCommand("SELECT version();", conn);
        var version = await cmd.ExecuteScalarAsync();
        return Results.Ok(new { postgres = version?.ToString() });
    }
    catch (Exception ex)
    {
        return Results.Problem($"DB error: {ex.Message}");
    }
});

app.MapGet("/info", () => Results.Ok(new
{
    app = "CloudApp",
    version = "1.1.0",
    runtime = ".NET 10",
    server = Environment.MachineName,
    os = Environment.OSVersion.ToString()
}));

app.Run("http://0.0.0.0:5000");