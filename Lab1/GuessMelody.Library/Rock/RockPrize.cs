namespace GuessMelody.Library.Rock;

/// <summary>Конкретний продукт: приз за рок-мелодію.</summary>
public class RockPrize : IPrize
{
    public string Name => "Платинова гітара";

    public int Points => 200;
}
