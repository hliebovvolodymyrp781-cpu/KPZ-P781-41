namespace GuessMelody.Library.Pop;

/// <summary>Конкретний продукт: приз за поп-мелодію.</summary>
public class PopPrize : IPrize
{
    public string Name => "Золотий мікрофон";

    public int Points => 100;
}
