using System.Text.Json.Serialization;
using System.Collections.Generic;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Mvc;

namespace AbortRebortThe2nd_MinimalAPIsThroughAppClassExtensions
    .Weather
    .Data
    .Models;

public sealed record WeatherAPIQueryParams
{

}

/// <summary>
/// This is what we want to write to the DB. ICollections of these.
/// </summary>
public sealed record WeatherResponseDatum(
    DateTime time,
    float? temperature_2m,
    float? precipitation,
    float? rain,
    float? snowfall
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
    public long WeatherResponseID { get; set; }

    // the 'x-axis', as it were.
    public ICollection<DateTime> time { get; set; } = [];

    // each of these can be considered a 'y-axis' for the 'x-axis' above.
    // (each collection name corresponds to a param passed in the URI for the API call)
    public ICollection<float>? temperature_2m { get; set; }
    public ICollection<float>? precipitation { get; set; }
    public ICollection<float>? rain { get; set; }
    public ICollection<float>? snowfall { get; set; }
}

/// <summary>
/// A placeholder object for the API response - specifically response unit labels.
/// </summary>
public sealed record UnitsUsed
{
    // default constructor
    public UnitsUsed() {}
    
    // primary and foreign keys
    public long WeatherResponseID { get; set; }

    public string? time { get; set; } 
    
    public string? temperature_2m { get; set; }
        
    public string? rain { get; set; }
        
    public string? snowfall { get; set; }
        
}

    
public sealed class OpenMeteoAPIResponse
{
    public OpenMeteoAPIResponse() {}
    
    // public and private keys
    public long WeatherResponseID { get; set; }
    public long IndividualWeatherDataInstanceID { get; set; }
    public long UnitsUsedID { get; set; }

    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string? Timezone { get; set; }
        = "UTC-7";

    /// <summary>
    /// An object representing the units used for each array of data 
    /// matched by name to the query results array in question.
    /// </summary>
    public UnitsUsed HourlyUnits { get; set; }
        = new();

    /// <summary>
    /// An object with response arrays for each category queried, including a 'time' collection as a shared X-axis.
    /// </summary>
    public IndividualWeatherData Hourly { get; set; } 
        = new();    
}