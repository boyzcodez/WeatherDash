# WeatherDash

A small WPF weather dashboard. Built as a learning project to show how a typical
C# app talks to a web API and turns JSON into objects.

## What it does

Type a city, press Enter, and the app fetches current weather from the
[Open-Meteo](https://open-meteo.com) API and displays it.

## Why these choices

- **Open-Meteo** — free and requires no API key, so the focus stays on the C#
  side rather than auth setup.
- **WPF** — the standard desktop UI on Windows. Plenty of examples online and
  the XAML/code-behind split mirrors HTML/JS, which makes it approachable.
- **`HttpClient` + `System.Text.Json`** — both built into .NET. No NuGet
  packages needed; this is the modern baseline for HTTP and JSON in C#.

## Running it

```
dotnet run
```

Requires .NET 8 SDK or newer.

## Project layout

```
WeatherDash.csproj          project metadata (target framework, WPF flag)
App.xaml / App.xaml.cs      WPF entry point — boilerplate, ignore at first
MainWindow.xaml             UI layout (declarative)
MainWindow.xaml.cs          event handlers, glues UI to the service
Models/
  WeatherModels.cs          C# classes that mirror the API's JSON shape
Services/
  WeatherService.cs         wraps HttpClient — the "API client" layer
  WeatherCodeMap.cs         numeric weather codes → readable text
```

## Reading order

1. `WeatherDash.csproj` — what kind of app this is.
2. `Models/WeatherModels.cs` — the shape of the data the API returns.
3. `Services/WeatherService.cs` — the two HTTP calls that fetch it.
4. `MainWindow.xaml` — the UI layout and named elements.
5. `MainWindow.xaml.cs` — how a button click ends up showing weather.

## How a request flows

```
user types city
    ↓
SearchButton_Click  (MainWindow.xaml.cs)
    ↓
WeatherService.FindLocationAsync(city)        →  geocoding-api.open-meteo.com
    ↓
WeatherService.GetCurrentWeatherAsync(lat,lon) →  api.open-meteo.com
    ↓
text blocks updated with the results
```

## Concepts demonstrated

- `async`/`await` for non-blocking network calls.
- `HttpClient` as a single shared instance (the recommended pattern).
- `GetFromJsonAsync<T>()` — fetch and deserialise in one call.
- `[JsonPropertyName]` to map snake_case JSON to C# properties.
- `CultureInfo.InvariantCulture` when formatting numbers into URLs.
- Separation of concerns: UI code does no HTTP, service code does no UI.
