namespace GuessMelody.Library;

// Абстрактний продукт 2: підказка до мелодії.
public interface IHint
{
    // Текст підказки.
    string Text { get; }

    // У скільки разів підказка зменшує виграш (наприклад, 2 - удвічі).
    int PenaltyDivider { get; }
}
