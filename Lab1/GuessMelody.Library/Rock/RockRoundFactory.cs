namespace GuessMelody.Library.Rock;

/// <summary>Конкретна фабрика 2: раунд "Рок".</summary>
public class RockRoundFactory : IRoundFactory
{
    public string Category => "Рок";

    public IMelody CreateMelody() => new RockMelody();

    public IHint CreateHint() => new RockHint();

    public IPrize CreatePrize() => new RockPrize();
}
