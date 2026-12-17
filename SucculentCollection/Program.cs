using Microsoft.EntityFrameworkCore;
using SucculentCollection.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=succulents.db"));
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
    var connection = db.Database.GetDbConnection();
    await connection.OpenAsync();

    var existingColumns = new HashSet<string>();

    await using (var check = connection.CreateCommand())
    {
        check.CommandText = "PRAGMA table_info('Plants');";

        await using var reader = await check.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            existingColumns.Add(reader.GetString(1));
        }
    }

    var columnsToAdd = new Dictionary<string, string>
    {
        ["ImagePath"] = "TEXT NULL",
        ["InquiryPrice"] = "TEXT NULL",
        ["SellerName"] = "TEXT NULL",
        ["SellerUrl"] = "TEXT NULL"
    };

    foreach (var column in columnsToAdd)
    {
        if (existingColumns.Contains(column.Key))
        {
            continue;
        }

        await using var alter = connection.CreateCommand();
        alter.CommandText =
            $"ALTER TABLE Plants ADD COLUMN {column.Key} {column.Value};";
        await alter.ExecuteNonQueryAsync();
    }

    await connection.CloseAsync();
}
app.MapControllers();
app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
