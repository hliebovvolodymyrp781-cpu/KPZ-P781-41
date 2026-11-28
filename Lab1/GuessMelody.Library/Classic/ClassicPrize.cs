namespace GuessMelody.Library.Classic;

// Конкретний продукт: приз за класичну мелодію.
public class ClassicPrize : IPrize
{
    public string Name => "Кришталевий скрипковий ключ";

    public int Points => 300;
}
