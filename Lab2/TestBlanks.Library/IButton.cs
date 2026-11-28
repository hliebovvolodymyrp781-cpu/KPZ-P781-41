namespace TestBlanks.Library;

// кнопка для відповіді
public interface IButton
{
    string Text { get; set; }

    void Draw();

    void Click();
}
