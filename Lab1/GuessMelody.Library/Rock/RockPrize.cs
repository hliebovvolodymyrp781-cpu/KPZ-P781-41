namespace GuessMelody.Library.Rock;

// Конкретний продукт: приз за рок-мелодію.
public class RockPrize : IPrize
{
    public string Name => "Платинова гітара";

    public int Points => 200;
}
