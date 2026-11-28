namespace GuessMelody.Library.Pop;

/// <summary>Конкретний продукт: підказка до поп-мелодії.</summary>
public class PopHint : IHint
{
    public string Text => "Пісню написав Володимир Івасюк у 1970 році, у назві є карпатська квітка.";

    public int PenaltyDivider => 2;
}
