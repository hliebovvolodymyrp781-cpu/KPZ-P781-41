namespace TestBlanks.Library;

// бланк з однією відповіддю
public class SingleAnswerBlank : TestBlank
{
    public override IButton CreateButton()
    {
        return new RadioButton();
    }
}
