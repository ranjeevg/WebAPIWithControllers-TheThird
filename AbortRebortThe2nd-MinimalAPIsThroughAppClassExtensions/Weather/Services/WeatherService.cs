using AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;
namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Services;

public sealed class OpenMeteoService
    ([FromKeyedServices("weatherForecastService")] IHttpClientFactory factory) 
    : IWeatherService
{
    public async Task<OpenMeteoAPIResponse> GetWeatherForecast(
        IHttpClientFactory factory,
        double latitude,
        double longitude,
        string timezone = "UTC-0700",
        string apiRequestParams = "temperature_2m,rain,snowfall")
    {
        var _client = factory.CreateClient();
        
        if ((_client as HttpClient) is null)
            return new OpenMeteoAPIResponse();
        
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

        string APIURI = $"{_client.BaseAddress?.ToString() ?? "NOT FOUND"}" +
            "?" + paramsStringForUri;

        try
        {
            var response = await _client
                .GetFromJsonAsync<OpenMeteoAPIResponse>($"{APIURI}", token);

            // if null, return new object
            if (response is null)
                return new OpenMeteoAPIResponse();

            // call the service method to write to DB here
            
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
