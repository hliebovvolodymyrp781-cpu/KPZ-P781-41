namespace GuessMelody.Library.Rock;

// Конкретний продукт: рок-мелодія.
public class RockMelody : IMelody
{
    public string Title => "Обійми";

    public string Author => "Океан Ельзи";

    public IReadOnlyList<string> Options { get; } = new[]
    {
        "Обійми",
        "Без бою",
        "Вона"
    };

    public int CorrectOption => 1;

    public string Play()
    {
        return "♪ ♫ Звучить повільна рок-балада: фортепіано, потім вступають гітари та барабани...";
    }
}
