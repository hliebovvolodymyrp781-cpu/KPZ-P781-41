namespace GuessMelody.Library;

// Абстрактна фабрика раунду гри "Вгадай мелодію".
// Створює сімейство пов'язаних об'єктів одного жанру:
// мелодію, підказку до неї та приз.
public interface IRoundFactory
{
    // Назва категорії (жанру) раунду.
    string Category { get; }

    IMelody CreateMelody();

    IHint CreateHint();

    IPrize CreatePrize();
}
