namespace BehavioralPatterns.Behavioral.TemplateMethod;

// Абстрактний клас із "шаблонним" методом Prepare(),
// який задає СКЕЛЕТ алгоритму. Кроки перевизначаються в нащадках.
public abstract class Beverage
{
    public void Prepare()
    {
        BoilWater();
        Brew();
        PourInCup();
        if (CustomerWantsCondiments()) AddCondiments();
    }

    private void BoilWater() => Console.WriteLine("  Кип'ятимо воду");
    private void PourInCup() => Console.WriteLine("  Наливаємо у чашку");

    protected abstract void Brew();
    protected abstract void AddCondiments();

    // "Hook" — нащадки можуть перевизначити, базова відповідь — так.
    protected virtual bool CustomerWantsCondiments() => true;
}
