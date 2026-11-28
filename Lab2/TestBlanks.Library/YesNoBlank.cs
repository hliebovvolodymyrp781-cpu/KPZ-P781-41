namespace TestBlanks.Library;

// бланк з відповіддю так або ні
public class YesNoBlank : TestBlank
{
    public override IButton CreateButton()
    {
        return new Button();
    }
}
