using System.Text.Json.Serialization;

namespace WeatherDash.Models;

// Open-Meteo uses snake_case in its JSON, so each property is mapped explicitly
// with [JsonPropertyName]. The deserializer fills these objects from the response.

public class GeocodingResponse
{
    [JsonPropertyName("results")]
    public List<Location>? Results { get; set; }
}

public class Location
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("country")]
    public string Country { get; set; } = "";

    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }
}

public class WeatherResponse
{
    [JsonPropertyName("current")]
    public CurrentWeather? Current { get; set; }

    [JsonPropertyName("current_units")]
    public CurrentUnits? Units { get; set; }
}

public class CurrentWeather
{
    [JsonPropertyName("time")]
    public string Time { get; set; } = "";

    [JsonPropertyName("temperature_2m")]
    public double Temperature { get; set; }

    [JsonPropertyName("wind_speed_10m")]
    public double WindSpeed { get; set; }

    [JsonPropertyName("weather_code")]
    public int WeatherCode { get; set; }
}

public class CurrentUnits
{
    [JsonPropertyName("temperature_2m")]
    public string Temperature { get; set; } = "";

    [JsonPropertyName("wind_speed_10m")]
    public string WindSpeed { get; set; } = "";
}
