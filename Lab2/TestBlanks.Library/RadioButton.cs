namespace TestBlanks.Library;

// кнопка, коли можна вибрати тільки одну відповідь
public class RadioButton : IButton
{
    private bool selected = false;

    public string Text { get; set; } = "";

    public void Draw()
    {
        if (selected)
            Console.WriteLine("(*) " + Text);
        else
            Console.WriteLine("( ) " + Text);
    }

    public void Click()
    {
        selected = true;
    }
}
