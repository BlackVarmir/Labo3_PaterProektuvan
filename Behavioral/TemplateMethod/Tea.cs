namespace BehavioralPatterns.Behavioral.TemplateMethod;

public class Tea : Beverage
{
    protected override void Brew()         => Console.WriteLine("  Заварюємо чай");
    protected override void AddCondiments() => Console.WriteLine("  Додаємо лимон");
}
