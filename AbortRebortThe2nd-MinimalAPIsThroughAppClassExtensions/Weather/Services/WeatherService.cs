using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;
namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Services;

public sealed class OpenMeteoService(IHttpClientFactory _factory) : IWeatherService
{
    public HttpClient Client { get; set; }
    public async Task<OpenMeteoAPIResponse> GetWeatherForecast(
        double latitude,
        double longitude,
        string timezone = "UTC-0700",
        string apiRequestParams = "temperature_2m,rain,snowfall"
    )

    {
        Client = _factory.CreateClient("weatherForecastService")
            ?? 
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
            
            // call private method to save this to the local PostgreSQL instance. 
            
            return response as OpenMeteoAPIResponse
                ?? throw new Exception("No data returned."); 
        }
        // for debugging purposes only.
        catch (Exception e)
        {
            throw new (e.Message); 
        }
    }

}
