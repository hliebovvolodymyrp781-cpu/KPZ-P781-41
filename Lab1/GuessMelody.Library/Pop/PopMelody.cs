namespace GuessMelody.Library.Pop;

// Конкретний продукт: естрадна (поп) мелодія.
public class PopMelody : IMelody
{
    public string Title => "Червона рута";

    public string Author => "Володимир Івасюк";

    public IReadOnlyList<string> Options { get; } = new[]
    {
        "Водограй",
        "Червона рута",
        "Два кольори"
    };

    public int CorrectOption => 2;

    public string Play()
    {
        return "♪ ♫ Звучить легка естрадна мелодія: гітара, сопілка та запальний приспів...";
    }
}
