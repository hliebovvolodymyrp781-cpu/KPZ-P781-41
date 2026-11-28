namespace GuessMelody.Library;

// Абстрактний продукт 3: приз за вгадану мелодію.
public interface IPrize
{
    // Назва призу.
    string Name { get; }

    // Кількість балів за правильну відповідь.
    int Points { get; }
}
