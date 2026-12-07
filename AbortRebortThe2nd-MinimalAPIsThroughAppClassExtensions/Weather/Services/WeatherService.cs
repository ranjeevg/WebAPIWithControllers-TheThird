using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;

namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Services;

/// <summary>
/// An interface for a service to get weather data based on lat/long coordinates.
/// </summary>
public interface IWeatherService

{
    HttpClient Client { get; set; }

    Task<OpenMeteoAPIResponse> GetWeatherForecast(
        double _lat,
        double _long,
        string timezone = "UTC-0700",
        string apiRequestParams = "temperature_2m,rain,snowfall"
    );
}

public sealed class OpenMeteoService(IHttpClientFactory _factory) : IWeatherService
{
    public HttpClient Client { get; set; }
        = _factory.CreateClient("weatherForecastService");

    public async Task<OpenMeteoAPIResponse> GetWeatherForecast(
        double latitude,
        double longitude,
        string timezone = "UTC-0700",
        string apiRequestParams = "temperature_2m,rain,snowfall"
    )

    {
        if (Client is null || Client.BaseAddress is null)
            throw new Exception("HTTP Client not initialized.");

        // cancellation token
        CancellationToken token = CancellationToken.None;
        token.ThrowIfCancellationRequested();

        var queryParams = new Dictionary<string, string>
        {
            ["latitude"] = $"{latitude}",
            ["longitude"] = $"{longitude}",
            ["timezone"] = timezone,
            ["hourly"] = apiRequestParams
        };

        var UriParams = queryParams
            // select each entry in the hash table and formatting it as a string of format
                // [KeyName]=[Value]
            .Select(kv => $"{Uri.EscapeDataString(kv.Key)}={Uri.EscapeDataString(kv.Value?.ToString() ?? "<null>")}");

        string paramsStringForUri = String.Join("&", UriParams);

        string APIURI = $"{Client.BaseAddress?.ToString() ?? "NOT FOUND"}" +
            "?" + paramsStringForUri;

        try
        {
            var response = await Client
                .GetFromJsonAsync<OpenMeteoAPIResponse>($"{APIURI}", token);

            // if null, return new object
            if (response is null)
                return new OpenMeteoAPIResponse();

            // manipulate CompressedData from the API response
            ICollection<WeatherResponseDatum> compressedData = [];

            var timeData = response.Hourly.time
                as ICollection<DateTime>;
            var tempData = response.Hourly.temperature_2m 
                as ICollection<float>;
            var precipitationData = response.Hourly.precipitation
                as ICollection<float>;
            var rainfallData = response.Hourly.rain 
                as ICollection<float>;
            var snowfallData = response.Hourly.snowfall
                as ICollection<float>;
            
            return response as OpenMeteoAPIResponse
                ?? throw new Exception("No data returned."); 
            
            // call private method to save this to the local PostgreSQL instance. 
        }
        // for debugging purposes only.
        catch (Exception e)
        {
            throw new (e.Message); 
        }
    }

}
