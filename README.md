# КПЗ, група П-781-41

Репозиторій з лабораторними роботами з дисципліни «Конструювання програмного забезпечення» (2026/2027 н.р.).

Створено в межах практичної роботи **ПР1. Робота з системою контролю версій**.

**Виконав:** Глєбов Володимир Володимирович, група П-781-41

**Заклад освіти:** Київський фаховий коледж комп'ютерних технологій та економіки НАУ

## Зміст

| Папка | Робота | Патерн |
|-------|--------|--------|
| [Lab1](Lab1) | Лаб 1. Реалізація Абстрактної фабрики | Abstract Factory |

## Лаб 1. Абстрактна фабрика

**Варіант 5: абстрактна фабрика гри «Вгадай мелодію».**

Фабрика створює все потрібне для одного раунду гри в певному жанрі: мелодію, підказку до неї та приз.

Рішення `Lab1/Lab1.sln` складається з двох проєктів:

- `GuessMelody.Library` — бібліотека класів (збирається в окрему `GuessMelody.Library.dll`), у якій реалізовано патерн;
- `GuessMelody.App` — консольний застосунок (клієнт), який використовує бібліотеку.

### Учасники патерну

| Роль | Класи |
|------|-------|
| Абстрактна фабрика | `IRoundFactory` |
| Конкретні фабрики | `PopRoundFactory`, `RockRoundFactory`, `ClassicRoundFactory` |
| Абстрактні продукти | `IMelody`, `IHint`, `IPrize` |
| Конкретні продукти | `PopMelody`, `PopHint`, `PopPrize`, `RockMelody`, `RockHint`, `RockPrize`, `ClassicMelody`, `ClassicHint`, `ClassicPrize` |
| Клієнт | `GameRound` |

### Діаграма класів

```mermaid
classDiagram
    class IRoundFactory {
        <<interface>>
        +Category string
        +CreateMelody() IMelody
        +CreateHint() IHint
        +CreatePrize() IPrize
    }
    class IMelody {
        <<interface>>
        +Title string
        +Author string
        +Options IReadOnlyList~string~
        +CorrectOption int
        +Play() string
    }
    class IHint {
        <<interface>>
        +Text string
        +PenaltyDivider int
    }
    class IPrize {
        <<interface>>
        +Name string
        +Points int
    }

    IRoundFactory <|.. PopRoundFactory
    IRoundFactory <|.. RockRoundFactory
    IRoundFactory <|.. ClassicRoundFactory

    IMelody <|.. PopMelody
    IMelody <|.. RockMelody
    IMelody <|.. ClassicMelody
    IHint <|.. PopHint
    IHint <|.. RockHint
    IHint <|.. ClassicHint
    IPrize <|.. PopPrize
    IPrize <|.. RockPrize
    IPrize <|.. ClassicPrize

    PopRoundFactory ..> PopMelody : створює
    PopRoundFactory ..> PopHint : створює
    PopRoundFactory ..> PopPrize : створює
    RockRoundFactory ..> RockMelody : створює
    RockRoundFactory ..> RockHint : створює
    RockRoundFactory ..> RockPrize : створює
    ClassicRoundFactory ..> ClassicMelody : створює
    ClassicRoundFactory ..> ClassicHint : створює
    ClassicRoundFactory ..> ClassicPrize : створює

    GameRound --> IRoundFactory
    GameRound --> IMelody
    GameRound --> IHint
    GameRound --> IPrize
```

### Як запустити

Потрібен .NET SDK 11.

```
cd Lab1
dotnet run --project GuessMelody.App
```

Або відкрити `Lab1/Lab1.sln` у Visual Studio, зробити `GuessMelody.App` стартовим проєктом і натиснути F5.

### Як грати

1. Обрати категорію раунду: поп-музика, рок або класика.
2. Прочитати опис мелодії та ввести номер варіанта відповіді.
3. Якщо відповідь неправильна, гра показує підказку і дає другу спробу, але за менший виграш.
4. Пункт `0` завершує гру і показує загальний рахунок.
