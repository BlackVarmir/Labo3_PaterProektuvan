namespace BehavioralPatterns.Behavioral.Observer;

public class CurrentConditionsDisplay : IObserver
{
    public void Update(float t, float h, float p)
        => Console.WriteLine($"     → [Current] {t}°C, вологість {h}%");
}

public class StatisticsDisplay : IObserver
{
    private float _sum;
    private int _count;
    public void Update(float t, float h, float p)
    {
        _sum += t; _count++;
        Console.WriteLine($"     → [Stats] середня T={_sum / _count:F1}°C за {_count} вимірів");
    }
}

public class ForecastDisplay : IObserver
{
    private float _lastPressure = -1;
    public void Update(float t, float h, float p)
    {
        string forecast = _lastPressure < 0           ? "невідомо (перший вимір)"
                       : p > _lastPressure            ? "буде сонячно"
                       : p < _lastPressure            ? "очікуються опади"
                                                      : "без змін";
        _lastPressure = p;
        Console.WriteLine($"     → [Forecast] {forecast}");
    }
}
