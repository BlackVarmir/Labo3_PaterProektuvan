namespace BehavioralPatterns.Behavioral.Observer;

public class WeatherStation : ISubject
{
    private readonly List<IObserver> _observers = new();
    private float _temperature, _humidity, _pressure;

    public void RegisterObserver(IObserver o) => _observers.Add(o);
    public void RemoveObserver(IObserver o)   => _observers.Remove(o);

    public void NotifyObservers()
    {
        foreach (var o in _observers)
            o.Update(_temperature, _humidity, _pressure);
    }

    public void SetMeasurements(float t, float h, float p)
    {
        _temperature = t; _humidity = h; _pressure = p;
        Console.WriteLine($"  [WeatherStation] нові дані: T={t}°C, H={h}%, P={p} мм");
        NotifyObservers();
    }
}
