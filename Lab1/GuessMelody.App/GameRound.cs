using GuessMelody.Library;

namespace GuessMelody.App;

/// <summary>
/// Клієнт патерну. Працює тільки з абстракціями (IRoundFactory, IMelody, IHint, IPrize)
/// і не знає, об'єкти якого саме жанру йому створила фабрика.
/// </summary>
public class GameRound
{
    private readonly string _category;
    private readonly IMelody _melody;
    private readonly IHint _hint;
    private readonly IPrize _prize;

    public GameRound(IRoundFactory factory)
    {
        _category = factory.Category;
        _melody = factory.CreateMelody();
        _hint = factory.CreateHint();
        _prize = factory.CreatePrize();
    }

    /// <summary>Проводить раунд і повертає кількість зароблених балів.</summary>
    public int Play()
    {
        Console.WriteLine();
        Console.WriteLine($"=== Раунд: {_category} ===");
        Console.WriteLine($"Приз раунду: {_prize.Name} ({_prize.Points} балів)");
        Console.WriteLine(_melody.Play());
        ShowOptions();

        // Перша спроба - без підказки, за повну кількість балів.
        if (ReadAnswer() == _melody.CorrectOption)
        {
            return Win(_prize.Points);
        }

        // Друга спроба - з підказкою, але виграш зменшується.
        Console.WriteLine("Неправильно. Підказка: " + _hint.Text);
        if (ReadAnswer() == _melody.CorrectOption)
        {
            return Win(_prize.Points / _hint.PenaltyDivider);
        }

        Console.WriteLine($"Не вгадали. Це була мелодія \"{_melody.Title}\" ({_melody.Author}).");
        return 0;
    }

    private void ShowOptions()
    {
        Console.WriteLine("Що це за мелодія?");
        for (int i = 0; i < _melody.Options.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {_melody.Options[i]}");
        }
    }

    private static int ReadAnswer()
    {
        Console.Write("Ваша відповідь (номер): ");
        string? input = Console.ReadLine();
        return int.TryParse(input, out int number) ? number : 0;
    }

    private int Win(int points)
    {
        Console.WriteLine($"Правильно! Це \"{_melody.Title}\" ({_melody.Author}).");
        Console.WriteLine($"Ви отримуєте приз \"{_prize.Name}\": +{points} балів.");
        return points;
    }
}
