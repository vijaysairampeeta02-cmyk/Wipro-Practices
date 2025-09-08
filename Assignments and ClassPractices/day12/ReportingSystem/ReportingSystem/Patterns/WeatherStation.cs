using System.Collections.Generic;

/// <summary>
/// Class implementing the Observer pattern for weather updates.
/// </summary>
public class WeatherStation
{
    private List<IWeatherObserver> _observers = new List<IWeatherObserver>();

    /// <summary>
    /// Registers an observer to receive updates.
    /// </summary>
    /// <param name="observer">The observer to register.</param>
    public void RegisterObserver(IWeatherObserver observer)
    {
        _observers.Add(observer);
    }

    /// <summary>
    /// Unregisters an observer from receiving updates.
    /// </summary>
    /// <param name="observer">The observer to unregister.</param>
    public void UnregisterObserver(IWeatherObserver observer)
    {
        _observers.Remove(observer);
    }

    /// <summary>
    /// Notifies all registered observers of a state change.
    /// </summary>
    public void NotifyObservers()
    {
        foreach (var observer in _observers)
        {
            observer.Update();
        }
    }
}
