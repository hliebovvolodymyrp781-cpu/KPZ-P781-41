namespace GuessMelody.Library.Rock;

// Конкретний продукт: підказка до рок-мелодії.
public class RockHint : IHint
{
    public string Text => "Пісня гурту \"Океан Ельзи\" з альбому \"Земля\" (2013).";

    public int PenaltyDivider => 2;
}
