/// <summary>
/// Interface for weather observers.
/// </summary>
public interface IWeatherObserver
{
    void Update();
}

/// <summary>
/// Class that displays weather updates.
/// </summary>
public class WeatherDisplay : IWeatherObserver
{
    /// <summary>
    /// Updates the display with new weather data.
    /// </summary>
    public void Update()
    {
        // Logic to update display
    }
}
