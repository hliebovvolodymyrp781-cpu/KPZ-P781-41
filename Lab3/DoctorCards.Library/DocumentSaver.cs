namespace DoctorCards.Library;

// збереження документів в файли
public class DocumentSaver
{
    private static DocumentSaver? instance;

    private string folder = "documents";

    private DocumentSaver()
    {
        Directory.CreateDirectory(folder);
    }

    public static DocumentSaver GetInstance()
    {
        if (instance == null)
            instance = new DocumentSaver();
        return instance;
    }

    public void Save(string name, string text)
    {
        string path = Path.Combine(folder, name);
        File.WriteAllText(path, text);
    }
}
