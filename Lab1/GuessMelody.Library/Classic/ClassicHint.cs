namespace GuessMelody.Library.Classic;

// Конкретний продукт: підказка до класичної мелодії.
public class ClassicHint : IHint
{
    public string Text => "Твір Миколи Леонтовича, у світі відомий як \"Carol of the Bells\".";

    public int PenaltyDivider => 3;
}
