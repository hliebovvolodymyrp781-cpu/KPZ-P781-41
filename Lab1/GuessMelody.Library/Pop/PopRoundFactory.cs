namespace GuessMelody.Library.Pop;

/// <summary>Конкретна фабрика 1: раунд "Поп-музика".</summary>
public class PopRoundFactory : IRoundFactory
{
    public string Category => "Поп-музика";

    public IMelody CreateMelody() => new PopMelody();

    public IHint CreateHint() => new PopHint();

    public IPrize CreatePrize() => new PopPrize();
}
