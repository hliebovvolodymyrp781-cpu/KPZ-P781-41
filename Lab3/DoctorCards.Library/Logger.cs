namespace DoctorCards.Library;

// лог дій користувача
public class Logger
{
    private static Logger? instance;

    private DocumentSaver saver;
    private string text = "";

    private Logger()
    {
        saver = DocumentSaver.GetInstance();
    }

    public static Logger GetInstance()
    {
        if (instance == null)
            instance = new Logger();
        return instance;
    }

    public void Log(string message)
    {
        text += DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss") + "  " + message + "\n";
        // лог зберігається через DocumentSaver
        saver.Save("log.txt", text);
    }
}
