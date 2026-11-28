using System.Text;
using GuessMelody.App;
using GuessMelody.Library;
using GuessMelody.Library.Classic;
using GuessMelody.Library.Pop;
using GuessMelody.Library.Rock;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Гра \"Вгадай мелодію\"");
Console.WriteLine("Лабораторна робота 1. Патерн \"Абстрактна фабрика\", варіант 5");

int totalScore = 0;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Оберіть категорію раунду:");
    Console.WriteLine("  1. Поп-музика");
    Console.WriteLine("  2. Рок");
    Console.WriteLine("  3. Класика");
    Console.WriteLine("  0. Завершити гру");
    Console.Write("Ваш вибір: ");

    string? choice = Console.ReadLine();

    // Кінець введення або пункт "0" - виходимо з гри.
    if (choice is null || choice.Trim() == "0")
    {
        break;
    }

    // Єдине місце, де програма знає про конкретні фабрики.
    IRoundFactory? factory = choice.Trim() switch
    {
        "1" => new PopRoundFactory(),
        "2" => new RockRoundFactory(),
        "3" => new ClassicRoundFactory(),
        _ => null
    };

    if (factory is null)
    {
        Console.WriteLine("Такої категорії немає, спробуйте ще раз.");
        continue;
    }

    var round = new GameRound(factory);
    totalScore += round.Play();
    Console.WriteLine($"Загальний рахунок: {totalScore}");
}

Console.WriteLine();
Console.WriteLine($"Гру завершено. Ваш результат: {totalScore} балів.");
