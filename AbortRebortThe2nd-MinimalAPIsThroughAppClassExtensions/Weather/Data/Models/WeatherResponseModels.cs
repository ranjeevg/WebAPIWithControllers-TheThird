using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions.Weather.Data.Models;

public sealed record WeatherAPIQueryParams
{

}

/// <summary>
/// An interface for a service to get weather data based on lat/long coordinates.
/// </summary>
public interface IWeatherService
{
    Task<OpenMeteoAPIResponse> GetWeatherForecast(
        [FromKeyedServices(WeatherSliceConstants.KeyedClientName)] 
            IHttpClientFactory _factory,
        double _lat,
        double _long,
        string timezone = "UTC-0700",
        string apiRequestParams = "temperature_2m,rain,snowfall"
    );
}

/// <summary>
/// This is what we want to write to the DB. ICollections of these.
/// </summary>
public sealed record WeatherResponseDatum(
    DateTime TimeDatum,
    float? Temperature2m,
    float? Precipitation,
    float? Rain,
    float? Snowfall
);

/// <summary>
/// A wrapper for individual method data. 
/// <br /><br />
/// Arrays of other things (moisture percentages, etc.) to get added here in a similar manner.
/// </summary>
public sealed class IndividualWeatherData
{
    public IndividualWeatherData() {}
    // primary and foreign keys
    public long WeatherResponseID { get; init; }

    // the 'x-axis', as it were.
    // specific jsonpropertyname attribute specified because time is a data type on postgresql - other values don't have that complication
    [JsonPropertyName("time")]
    public ICollection<DateTime> time_datum { get; init; } = [];

    // each of these can be considered a 'y-axis' for the 'x-axis' above.
    // (each collection name corresponds to a param passed in the URI for the API call)
    public ICollection<float>? temperature_2m { get; init; }
    public ICollection<float>? precipitation { get; init; }
    public ICollection<float>? rain { get; init; }
    public ICollection<float>? snowfall { get; init; }
}

/// <summary>
/// A placeholder object for the API response - specifically response unit labels.
/// </summary>
public sealed record UnitsUsed
{
    // default constructor
    public UnitsUsed() {}
    
    // primary and foreign keys
    public long WeatherResponseID { get; init; }

    public string? time { get; init; } 
    
    public string? temperature_2m { get; init; }
        
    public string? rain { get; init; }
        
    public string? snowfall { get; init; }
        
}

///<summary>
/// The weather forecast response model.
/// </summary>
public sealed class OpenMeteoAPIResponse
{
    public OpenMeteoAPIResponse() {}
    
    // public and private keys
    public long WeatherResponseID { get; init; }
    public long IndividualWeatherDataInstanceID { get; init; }
    public long UnitsUsedID { get; init; }

    public double Latitude { get; init; }
    public double Longitude { get; init; }
    public string? Timezone { get; init; }
        = "UTC-7";

    /// <summary>
    /// An object representing the units used for each array of data 
    /// matched by name to the query results array in question.
    /// </summary>
    public UnitsUsed HourlyUnits { get; init; }
        = new();

    /// <summary>
    /// An object with response arrays for each category queried, including a 'time' collection as a shared X-axis.
    /// </summary>
    public IndividualWeatherData Hourly { get; init; } 
        = new();    
}