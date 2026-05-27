namespace BehavioralPatterns.Behavioral.TemplateMethod;

public class Coffee : Beverage
{
    private readonly bool _withCondiments;
    public Coffee(bool withCondiments = true) => _withCondiments = withCondiments;

    protected override void Brew()         => Console.WriteLine("  Готуємо еспресо");
    protected override void AddCondiments() => Console.WriteLine("  Додаємо молоко та цукор");
    protected override bool CustomerWantsCondiments() => _withCondiments;
}
