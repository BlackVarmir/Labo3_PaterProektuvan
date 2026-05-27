// Демонстрація 10 поведінкових патернів проєктування.
// Цей файл показує, як викликати кожен патерн.
// У реальному проєкті блоки 1–10 додаються до існуючого Program.cs
// (поряд із демо Creational та Structural).

using BehavioralPatterns.Behavioral.ChainOfResponsibility;
using BehavioralPatterns.Behavioral.Command;
using BehavioralPatterns.Behavioral.Iterator;
using BehavioralPatterns.Behavioral.Mediator;
using BehavioralPatterns.Behavioral.Memento;
using BehavioralPatterns.Behavioral.Observer;
using BehavioralPatterns.Behavioral.State;
using BehavioralPatterns.Behavioral.Strategy;
using BehavioralPatterns.Behavioral.TemplateMethod;
using BehavioralPatterns.Behavioral.Visitor;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("============================================================");
Console.WriteLine("  ЛАБА №3 — ПОВЕДІНКОВІ ПАТЕРНИ (10 шт.)");
Console.WriteLine("============================================================\n");

// ------------------ 1. CHAIN OF RESPONSIBILITY ------------------
Console.WriteLine("--- 1. Chain of Responsibility ---");
var junior  = new JuniorSupport();
var middle  = new MidSupport();
var senior  = new SeniorSupport();
var manager = new ManagerSupport();
junior.SetNext(middle).SetNext(senior).SetNext(manager);

junior.Handle(new SupportRequest("забув пароль",          RequestLevel.Trivial));
junior.Handle(new SupportRequest("баг у білінгу",         RequestLevel.Complex));
junior.Handle(new SupportRequest("впав production",       RequestLevel.Critical));
Console.WriteLine();

// ------------------ 2. COMMAND ------------------
Console.WriteLine("--- 2. Command ---");
var livingRoomLight = new Light("вітальня");
var tv              = new Television();
var remote          = new RemoteControl();

remote.SetCommand(0, new LightOnCommand(livingRoomLight));
remote.SetCommand(1, new LightOffCommand(livingRoomLight));
remote.SetCommand(2, new TvOnCommand(tv));

remote.PressButton(0);
remote.PressButton(2);
remote.PressButton(1);
remote.PressUndo();
Console.WriteLine();

// ------------------ 3. ITERATOR ------------------
Console.WriteLine("--- 3. Iterator ---");
var shelf = new BookShelf();
shelf.Add(new Book("Чистий код",       "Robert C. Martin"));
shelf.Add(new Book("CLR via C#",       "Jeffrey Richter"));
shelf.Add(new Book("Design Patterns",  "GoF"));

Console.WriteLine("  Прямий обхід:");
var it = shelf.CreateIterator();
while (it.HasNext()) Console.WriteLine($"    • {it.Next()}");

Console.WriteLine("  Зворотний обхід:");
var rev = shelf.CreateReverseIterator();
while (rev.HasNext()) Console.WriteLine($"    • {rev.Next()}");
Console.WriteLine();

// ------------------ 4. MEDIATOR ------------------
Console.WriteLine("--- 4. Mediator ---");
var room  = new ChatRoom();
var alice = new ChatUser("Аліса",  room);
var bob   = new ChatUser("Богдан", room);
var eve   = new ChatUser("Єва",    room);

alice.Send("Привіт усім!");
bob.Send("Привіт, Алісо");
Console.WriteLine();

// ------------------ 5. MEMENTO ------------------
Console.WriteLine("--- 5. Memento ---");
var editor  = new TextEditor();
var history = new History(editor);

editor.Type("Привіт, ");        history.Backup();
editor.Type("світе! ");         history.Backup();
editor.Type("Цей рядок зайвий.");
history.Undo();                 // → "Привіт, світе! "
history.Undo();                 // → "Привіт, "
Console.WriteLine($"  Підсумкове: «{editor.Content}»");
Console.WriteLine();

// ------------------ 6. OBSERVER ------------------
Console.WriteLine("--- 6. Observer ---");
var station = new WeatherStation();
station.RegisterObserver(new CurrentConditionsDisplay());
station.RegisterObserver(new StatisticsDisplay());
station.RegisterObserver(new ForecastDisplay());

station.SetMeasurements(22.5f, 65f, 750f);
station.SetMeasurements(24.0f, 70f, 752f);
station.SetMeasurements(20.0f, 80f, 748f);
Console.WriteLine();

// ------------------ 7. STATE ------------------
Console.WriteLine("--- 7. State ---");
var machine = new VendingMachine(initialCount: 2);
Console.WriteLine("  Сценарій 1: спроба обрати товар без монети");
machine.SelectProduct();
Console.WriteLine("  Сценарій 2: нормальна купівля");
machine.InsertCoin();
machine.SelectProduct();
Console.WriteLine("  Сценарій 3: купуємо останній і пробуємо ще раз");
machine.InsertCoin();
machine.SelectProduct();
machine.InsertCoin();        // має сказати, що товар закінчився
Console.WriteLine();

// ------------------ 8. STRATEGY ------------------
Console.WriteLine("--- 8. Strategy ---");
var cart = new ShoppingCart();
cart.AddItem(120m);
cart.AddItem(45.50m);
cart.AddItem(800m);

cart.Checkout(new CreditCardPayment("4111222233334444"));
cart.Checkout(new PayPalPayment("user@example.com"));
cart.Checkout(new CryptoPayment("bc1qxy2kgdygjrsqtzq2n0yrf2493p83kkfjhx0wlh"));
Console.WriteLine();

// ------------------ 9. TEMPLATE METHOD ------------------
Console.WriteLine("--- 9. Template Method ---");
Console.WriteLine("  Готуємо чай:");
new Tea().Prepare();
Console.WriteLine("  Готуємо каву (з добавками):");
new Coffee(withCondiments: true).Prepare();
Console.WriteLine("  Готуємо каву (без добавок):");
new Coffee(withCondiments: false).Prepare();
Console.WriteLine();

// ------------------ 10. VISITOR ------------------
Console.WriteLine("--- 10. Visitor ---");
var document = new List<IDocumentElement>
{
    new Heading("Звіт за квартал", 1),
    new Paragraph("Цього кварталу команда впровадила 10 поведінкових патернів."),
    new Hyperlink("Refactoring Guru", "https://refactoring.guru/uk/design-patterns/behavioral-patterns"),
    new Heading("Висновки", 2),
    new Paragraph("Усі патерни працюють як треба.")
};

Console.WriteLine("  → Експорт у HTML:");
var htmlVisitor = new HtmlExportVisitor();
foreach (var el in document) el.Accept(htmlVisitor);

Console.WriteLine("  → Експорт у Plain text:");
var textVisitor = new PlainTextVisitor();
foreach (var el in document) el.Accept(textVisitor);

Console.WriteLine("\n============================================================");
Console.WriteLine("  Усі 10 поведінкових патернів продемонстровано.");
Console.WriteLine("============================================================");
