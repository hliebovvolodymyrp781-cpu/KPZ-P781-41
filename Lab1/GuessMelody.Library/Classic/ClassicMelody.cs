namespace GuessMelody.Library.Classic;

/// <summary>Конкретний продукт: класична мелодія.</summary>
public class ClassicMelody : IMelody
{
    public string Title => "Щедрик";

    public string Author => "Микола Леонтович";

    public IReadOnlyList<string> Options { get; } = new[]
    {
        "Місячна соната",
        "Мелодія ля-мінор",
        "Щедрик"
    };

    public int CorrectOption => 3;

    public string Play()
    {
        return "♪ ♫ Звучить хор: короткий мотив із чотирьох нот повторюється знову і знову...";
    }
}
