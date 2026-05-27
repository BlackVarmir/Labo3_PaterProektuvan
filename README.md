# Лабораторна робота №3 — Поведінкові патерни (C# / .NET 8)

Реалізація **10 поведінкових патернів проєктування** за класифікацією
[Refactoring Guru](https://refactoring.guru/uk/design-patterns/behavioral-patterns).
Доповнює існуючий проєкт `CreationalPatterns` (лаби №1 та №2).

## Як підключити до існуючого репозиторію

1. Скопіюй папку `Behavioral/` у корінь проєкту поряд із `Creational/` та `Structural/`.
2. У `Program.cs` додай блок `--- 1. Chain of Responsibility ---` … `--- 10. Visitor ---`
   з цього `Program.cs` після демо структурних патернів (нічого не видаляючи).
3. Закомітити:
   ```bash
   git add Behavioral/ Program.cs README.md
   git commit -m "Lab 3: implement 10 behavioral design patterns (CoR, Command, Iterator, Mediator, Memento, Observer, State, Strategy, Template Method, Visitor)"
   git push
   ```

Цю папку (`lab3-behavioral/`) також можна запустити окремо: `dotnet run`.

## Структура

```
Behavioral/
├── ChainOfResponsibility/    1. CoR    — рівні підтримки користувачів
├── Command/                  2. Command — пульт із undo
├── Iterator/                 3. Iterator — власна колекція книг
├── Mediator/                 4. Mediator — чат-кімната
├── Memento/                  5. Memento — текстовий редактор з undo
├── Observer/                 6. Observer — метеостанція з підписниками
├── State/                    7. State   — торговий автомат
├── Strategy/                 8. Strategy — стратегії оплати в кошику
├── TemplateMethod/           9. Template Method — приготування напоїв
└── Visitor/                 10. Visitor — обхід структури документа
```

## Патерни

| # | Патерн                  | Сценарій у проєкті                                                              |
|---|-------------------------|---------------------------------------------------------------------------------|
| 1 | Chain of Responsibility | `SupportHandler` → `Junior → Mid → Senior → Manager`, кожен бере «по силах»     |
| 2 | Command                 | `RemoteControl` тримає `ICommand` у слотах + підтримує `Undo`                   |
| 3 | Iterator                | `BookShelf` віддає прямий та зворотний `IIterator<Book>`                        |
| 4 | Mediator                | `ChatRoom` пересилає повідомлення між `ChatUser`, користувачі не знають один одного |
| 5 | Memento                 | `TextEditor` створює `EditorMemento`, `History` як `Stack` для undo             |
| 6 | Observer                | `WeatherStation` повідомляє `Current/Statistics/Forecast` дисплеї               |
| 7 | State                   | `VendingMachine` ↔ `NoCoin/HasCoin/Sold/SoldOut` — поведінка міняється зі станом |
| 8 | Strategy                | `ShoppingCart.Checkout(IPaymentStrategy)` — `Card / PayPal / Crypto`            |
| 9 | Template Method         | `Beverage.Prepare()` задає скелет; `Tea`/`Coffee` перевизначають кроки + hook   |
| 10| Visitor                 | `IDocumentVisitor` обходить `Heading/Paragraph/Hyperlink`; візитори: HTML, plain text |

## Запуск

```bash
dotnet run
```

Вимоги: **.NET SDK 8.0+**.

## Перевірено

Білд: 0 warnings, 0 errors. Усі 10 патернів запускаються і дають очікуваний вивід
(перевірено локально на `dotnet 8.0.421`).

## Автор

Олександр (BlackVarmir), група 244А, ЧНУ ім. Юрія Федьковича.
