namespace GuessMelody.Library;

/// <summary>
/// Абстрактна фабрика раунду гри "Вгадай мелодію".
/// Створює сімейство пов'язаних об'єктів одного жанру:
/// мелодію, підказку до неї та приз.
/// </summary>
public interface IRoundFactory
{
    /// <summary>Назва категорії (жанру) раунду.</summary>
    string Category { get; }

    IMelody CreateMelody();

    IHint CreateHint();

    IPrize CreatePrize();
}
