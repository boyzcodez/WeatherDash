using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using WeatherDash.Services;

namespace WeatherDash;

public partial class MainWindow : Window
{
    private readonly WeatherService _weather = new();

    public MainWindow()
    {
        InitializeComponent();
        CityInput.Focus();
    }

    private async void SearchButton_Click(object sender, RoutedEventArgs e)
        => await LoadWeatherAsync();

    private async void CityInput_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) await LoadWeatherAsync();
    }

    private async Task LoadWeatherAsync()
    {
        var city = CityInput.Text.Trim();
        if (string.IsNullOrEmpty(city)) return;

        SearchButton.IsEnabled = false;
        StatusText.Text = "Loading...";
        ResultPanel.Visibility = Visibility.Collapsed;

        try
        {
            var location = await _weather.FindLocationAsync(city);
            if (location is null)
            {
                StatusText.Text = $"Could not find '{city}'.";
                return;
            }

            var weather = await _weather.GetCurrentWeatherAsync(location.Latitude, location.Longitude);
            if (weather?.Current is null)
            {
                StatusText.Text = "Weather data unavailable.";
                return;
            }

            LocationText.Text = $"{location.Name}, {location.Country}";
            ConditionText.Text = WeatherCodeMap.Describe(weather.Current.WeatherCode);
            TemperatureText.Text = $"Temperature: {weather.Current.Temperature} {weather.Units?.Temperature}";
            WindText.Text = $"Wind: {weather.Current.WindSpeed} {weather.Units?.WindSpeed}";
            UpdatedText.Text = $"Updated {weather.Current.Time}";

            StatusText.Text = "";
            ResultPanel.Visibility = Visibility.Visible;
        }
        catch (HttpRequestException ex)
        {
            StatusText.Text = $"Network error: {ex.Message}";
        }
        finally
        {
            SearchButton.IsEnabled = true;
        }
    }
}
