using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;
using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Services;
using Microsoft.AspNetCore.Mvc;

namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Extensions;

public static class WeatherEndpoints
{
    /// <summary>
    /// Handles mapping the APIs in this slice of the architecture, also keeping Program.cs clean.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static RouteGroupBuilder MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/weather")
            .WithTags("WeatherForecasts");
        
        // add routes to group following the pattern below
        // ' group.MapGet("<route>", <async Task delegate>); '
        group.MapGet("/getweatherforecast", GetWeatherForecast)
            .WithName("GetWeatherForecast");
        
        // eVenTuaLLy...
        return group;
    }

    /// <summary>
    /// Getting the forecast for a specified lat-long pair,
    /// <br />
    /// and optionally a timezone string.
    /// </summary>
    /// <returns></returns>
    private static async Task<IResult> GetWeatherForecast([FromServices] IWeatherService weatherService)
    {
        var response = await weatherService.GetWeatherForecast(49.1030268, -122.8486433);

        return (response as OpenMeteoAPIResponse) is null
            ? Results.NotFound(response)
            : Results.Ok(response);
    }
}