namespace TestBlanks.Library;

// бланк тесту
public abstract class TestBlank
{
    private List<IButton> buttons = new List<IButton>();

    public string Title { get; set; } = "";

    // фабричний метод
    public abstract IButton CreateButton();

    public void AddAnswer(string text)
    {
        IButton button = CreateButton();
        button.Text = text;
        buttons.Add(button);
    }

    public void Show()
    {
        Console.WriteLine(Title);
        for (int i = 0; i < buttons.Count; i++)
        {
            Console.Write((i + 1) + ". ");
            buttons[i].Draw();
        }
    }

    public void Click(int number)
    {
        if (number >= 1 && number <= buttons.Count)
            buttons[number - 1].Click();
    }
}
