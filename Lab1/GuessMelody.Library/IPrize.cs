namespace GuessMelody.Library;

/// <summary>
/// Абстрактний продукт 3: приз за вгадану мелодію.
/// </summary>
public interface IPrize
{
    /// <summary>Назва призу.</summary>
    string Name { get; }

    /// <summary>Кількість балів за правильну відповідь.</summary>
    int Points { get; }
}
