namespace GuessMelody.Library.Classic;

/// <summary>Конкретний продукт: приз за класичну мелодію.</summary>
public class ClassicPrize : IPrize
{
    public string Name => "Кришталевий скрипковий ключ";

    public int Points => 300;
}
