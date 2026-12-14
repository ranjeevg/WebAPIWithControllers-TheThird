using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data;
using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.DbContexts;


public sealed class WeatherDataContext(DbContextOptions<WeatherDataContext> options) : DbContext
{
    public DbSet<OpenMeteoAPIResponse> Predictions
        => Set<OpenMeteoAPIResponse>();

    public DbSet<IndividualWeatherData> IndividualWeatherData
        => Set<IndividualWeatherData>();

    public DbSet<UnitsUsed> UnitsUsed
        => Set<UnitsUsed>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // the 'response header' entity
        modelBuilder.Entity<OpenMeteoAPIResponse>(entity =>
        {
            entity.ToTable("forecast_header", "weather_forecasts")
                .HasKey(key => key.WeatherResponseID);

            entity.Property(response => response.WeatherResponseID)
                .HasColumnName("header_id")
                .ValueGeneratedOnAdd();
            entity.Property(response => response.Latitude)
                .HasColumnName("latitude");
            entity.Property(response => response.Longitude)
                .HasColumnName("longitude");
            entity.Property(response => response.Timezone)
                .HasColumnName("timezone_code")
                .HasMaxLength(32);

            // including compositions
            entity.HasOne(reference => reference.HourlyUnits)
                .WithOne()
                .HasForeignKey<UnitsUsed>(u => u.WeatherResponseID);

            entity.HasOne<IndividualWeatherData>(datum => datum.Hourly)
                .WithOne()
                .HasForeignKey<IndividualWeatherData>(datum => datum.WeatherResponseID);
        });

        // the component listing the units for each 'field' in the query
        modelBuilder.Entity<UnitsUsed>(entity =>
        {
            entity.ToTable("units_used", "weather_forecasts")
                .HasKey(key => key.WeatherResponseID);

            entity.Property(response => response.WeatherResponseID)
                .HasColumnName("forecast_header_id");
            entity.Property(response => response.rain)
                .HasColumnName("rain_units")
                .HasMaxLength(8);
            entity.Property((response => response.snowfall))
                .HasColumnName("snowfall_units")
                .HasMaxLength(8);
            entity.Property(response => response.temperature_2m)
                .HasColumnName("temperature_2m_units")
                .HasMaxLength(8);
            entity.Property(response => response.time)
                .HasColumnName("time_units")
                .HasMaxLength(16);
        });

        modelBuilder.Entity<IndividualWeatherData>(entity =>
        {
            entity.ToTable("weather_predictions", "weather_forecasts")
                .HasKey(key => key.WeatherResponseID);
            
            entity.Property(response => response.WeatherResponseID)
                .HasColumnName("forecast_header_id");
            entity.Property(response => response.time_datum)
                .HasColumnName("time_datum");
            entity.Property(response => response.rain)
                .HasColumnName("rain");
            entity.Property(response => response.snowfall)
                .HasColumnName("snowfall");
            entity.Property(response => response.temperature_2m)
                .HasColumnName("temperature_2m");
            entity.Property(response => response.precipitation)
                .HasColumnName("precipitation");
        });
    }
}