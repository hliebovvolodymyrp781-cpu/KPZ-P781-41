namespace GuessMelody.Library.Pop;

// Конкретний продукт: приз за поп-мелодію.
public class PopPrize : IPrize
{
    public string Name => "Золотий мікрофон";

    public int Points => 100;
}
