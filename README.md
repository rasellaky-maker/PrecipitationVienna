# PrecipitationVienna

A desktop **WinForms (.NET 8)** application that fetches current weather and forecast data from the **OpenWeatherMap API** and displays it in a clean form. Originally built for Vienna, but supports selecting other countries and cities.

This is my first larger pet project, built to learn how to work with external APIs and API keys.

## Features

- Current temperature for the selected city
- Weather forecast (every 3 hours) shown both as a table (`DataGridView`) and as a text list
- Country and city selection via dropdowns (fully set up for Austria, Germany, and Ukraine — other countries show partial data)
- Local date and time for the selected city, adjusted for its time zone and updated every second via a timer
- Data automatically refreshes when the city is changed

## Screenshot

*(add a screenshot of the form here, e.g. `docs/screenshot.png`, and embed it with `![Screenshot](docs/screenshot.png)`)*

## Tech Stack

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- [Newtonsoft.Json](https://www.newtonsoft.com/json) — deserializing API responses
- [OpenWeatherMap API](https://openweathermap.org/api) — current weather (`/data/2.5/weather`) and forecast (`/data/2.5/forecast`)

## Project Structure

```
PrecipitationVienna/
├── Program.cs                 # Entry point
├── Form/
│   ├── FormWetter.cs          # Main form and UI logic
│   └── FormWetter.Designer.cs
├── BusinesLogic/
│   └── WetterVerwaltung.cs    # API requests to OpenWeatherMap, response parsing
├── DataCenter/
│   ├── LandenRepository.cs    # List of countries for the combo box
│   └── StadteRepository.cs    # List of cities per country
├── Modul/
│   ├── WeatherResponse.cs     # Model for the /weather response
│   ├── ForecastResponse.cs    # Model for the /forecast response
│   ├── ForecastItems.cs       # A single forecast entry
│   └── MainInfo.cs            # Temperature, etc.
└── icon/
    └── wolkig.ico
```

## Getting Started

### Requirements

- Windows
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- A free API key from [openweathermap.org](https://openweathermap.org/api)

### Steps

1. Clone the repository:
   ```bash
   git clone https://github.com/rasellaky-maker/PrecipitationVienna.git
   cd PrecipitationVienna
   ```

2. Get your API key from [openweathermap.org](https://home.openweathermap.org/api_keys) and set it in `BusinesLogic/WetterVerwaltung.cs`:
   ```csharp
   public static string api = "YOUR_API_KEY";
   ```

3. Build and run the project:
   ```bash
   dotnet build
   dotnet run
   ```
   Or open `Wetter_WinForms.csproj` in Visual Studio and run with `F5`.

## How It Works

1. On startup, the form loads the current weather and forecast for Vienna via `WetterVerwaltung.GetWetterInfo()` and `GetForecastResponseInfo()`.
2. The API's JSON response is deserialized into the `WeatherResponse` / `ForecastResponse` models using Newtonsoft.Json.
3. The forecast is converted into a `DataTable` and shown in a grid, as well as line-by-line in a text box.
4. When a different city or country is selected in the dropdowns, the data is fetched again.

## Possible Improvements

- Move the API key out of the source code into config/environment variables
- Better error handling for missing internet connection or invalid city names (currently only partially handled in `GetWetterInfo`)
- Localize the UI (some text is currently in German)
- Weather condition icons instead of plain text

## Author

[rasellaky-maker](https://github.com/rasellaky-maker)
