using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.DbContexts;
using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Extensions;
using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;
using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// services per feature/slice
builder.Services.AddScoped<IWeatherService, OpenMeteoService>();

// add keyed HTTP client
builder.Services.AddHttpClient<IWeatherService, OpenMeteoService>("weatherForecastService", client => 
{
    client.BaseAddress = new Uri("https://api.open-meteo.com/v1/forecast");
    client.DefaultRequestHeaders.Add("Accept", "application/vnd.github.v3+json");
    client.DefaultRequestHeaders.Add("User-Agent", "DotNet11App");
    client.Timeout = TimeSpan.FromSeconds(30);
})
.AddAsKeyed();

var connectionString = builder.Configuration.GetConnectionString("DbConnString")
    ?? throw new InvalidOperationException($"Could not get connection string.");
;

// adding in the DbContext
builder.Services.AddDbContext<WeatherDataContext>
    (options => options.UseNpgsql(connectionString));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// to add in API endpoints by feature group here
app.MapWeatherEndpoints();

app.Run();