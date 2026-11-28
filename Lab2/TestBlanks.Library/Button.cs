namespace TestBlanks.Library;

// звичайна кнопка
public class Button : IButton
{
    private bool pressed = false;

    public string Text { get; set; } = "";

    public void Draw()
    {
        if (pressed)
            Console.WriteLine("[ " + Text + " ] - натиснуто");
        else
            Console.WriteLine("[ " + Text + " ]");
    }

    public void Click()
    {
        pressed = true;
    }
}
