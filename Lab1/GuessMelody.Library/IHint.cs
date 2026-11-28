namespace GuessMelody.Library;

/// <summary>
/// Абстрактний продукт 2: підказка до мелодії.
/// </summary>
public interface IHint
{
    /// <summary>Текст підказки.</summary>
    string Text { get; }

    /// <summary>У скільки разів підказка зменшує виграш (наприклад, 2 - удвічі).</summary>
    int PenaltyDivider { get; }
}
