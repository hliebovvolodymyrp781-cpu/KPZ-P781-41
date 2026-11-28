namespace GuessMelody.Library.Classic;

/// <summary>Конкретна фабрика 3: раунд "Класика".</summary>
public class ClassicRoundFactory : IRoundFactory
{
    public string Category => "Класика";

    public IMelody CreateMelody() => new ClassicMelody();

    public IHint CreateHint() => new ClassicHint();

    public IPrize CreatePrize() => new ClassicPrize();
}
