namespace GuessMelody.Library.Classic;

/// <summary>Конкретний продукт: підказка до класичної мелодії.</summary>
public class ClassicHint : IHint
{
    public string Text => "Твір Миколи Леонтовича, у світі відомий як \"Carol of the Bells\".";

    public int PenaltyDivider => 3;
}
