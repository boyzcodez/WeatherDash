using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using WeatherDash.Models;

namespace WeatherDash.Services;

public class WeatherService
{
    // One shared HttpClient for the whole app. Creating a new one per call
    // exhausts sockets, so the recommended pattern is a single static instance.
    private static readonly HttpClient _http = new();

    public async Task<Location?> FindLocationAsync(string cityName)
    {
        var encoded = Uri.EscapeDataString(cityName);
        var url = $"https://geocoding-api.open-meteo.com/v1/search?name={encoded}&count=1";

        var result = await _http.GetFromJsonAsync<GeocodingResponse>(url);
        return result?.Results?.FirstOrDefault();
    }

    public async Task<WeatherResponse?> GetCurrentWeatherAsync(double latitude, double longitude)
    {
        // Invariant culture forces "60.17" instead of "60,17" on locales that use comma decimals.
        var lat = latitude.ToString(CultureInfo.InvariantCulture);
        var lon = longitude.ToString(CultureInfo.InvariantCulture);
        var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}"
                + "&current=temperature_2m,wind_speed_10m,weather_code";

        return await _http.GetFromJsonAsync<WeatherResponse>(url);
    }
}
