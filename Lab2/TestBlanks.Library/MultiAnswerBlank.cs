namespace TestBlanks.Library;

// бланк з декількома відповідями
public class MultiAnswerBlank : TestBlank
{
    public override IButton CreateButton()
    {
        return new CheckButton();
    }
}
