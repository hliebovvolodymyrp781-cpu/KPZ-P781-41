namespace GuessMelody.Library.Rock;

// Конкретна фабрика 2: раунд "Рок".
public class RockRoundFactory : IRoundFactory
{
    public string Category => "Рок";

    public IMelody CreateMelody() => new RockMelody();

    public IHint CreateHint() => new RockHint();

    public IPrize CreatePrize() => new RockPrize();
}
