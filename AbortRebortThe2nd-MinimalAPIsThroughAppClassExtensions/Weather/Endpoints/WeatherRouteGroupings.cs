using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;
using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Endpoints;

/// <summary>
/// A handler for mapping endpoints related to the weather API.
/// </summary>
public static class WeatherEndpoints
{
    /// <summary>
    /// Handles mapping the APIs in this slice of the architecture, also keeping Program.cs clean.
    /// </summary>
    /// <param name="app"></param>
    /// <returns></returns>
    public static RouteGroupBuilder MapWeatherEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup(WeatherSliceConstants.URLPrefix)
            .WithTags(WeatherSliceConstants.URITags);
        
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
    private static async Task<IResult> GetWeatherForecast(
        [FromServices] IWeatherService weatherService, [FromKeyedServices(WeatherSliceConstants.KeyedClientName)] IHttpClientFactory factory)
    {
        // passing the factory and the coordinates to the DI-ed WeatherService for a response
        var response = await weatherService.GetWeatherForecast
            (factory,.1030268, -122.8486433);

        return (response as OpenMeteoAPIResponse) is null
            ? Results.NotFound(response)
            : Results.Ok(response);
    }
}