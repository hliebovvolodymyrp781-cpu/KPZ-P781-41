namespace TestBlanks.Library;

// кнопка, коли можна вибрати декілька відповідей
public class CheckButton : IButton
{
    private bool selected = false;

    public string Text { get; set; } = "";

    public void Draw()
    {
        if (selected)
            Console.WriteLine("[x] " + Text);
        else
            Console.WriteLine("[ ] " + Text);
    }

    // другий клік знімає галочку
    public void Click()
    {
        selected = !selected;
    }
}
