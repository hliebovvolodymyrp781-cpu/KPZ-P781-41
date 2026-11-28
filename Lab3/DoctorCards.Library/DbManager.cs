namespace DoctorCards.Library;

// доступ до бази даних картотеки
public class DbManager
{
    private static DbManager? instance;

    private Logger logger;

    // пацієнт і записи в його картці
    private Dictionary<string, List<string>> cards = new Dictionary<string, List<string>>();

    private DbManager()
    {
        logger = Logger.GetInstance();
        logger.Log("Підключення до бази даних");
    }

    public static DbManager GetInstance()
    {
        if (instance == null)
            instance = new DbManager();
        return instance;
    }

    public void AddPatient(string name)
    {
        if (cards.ContainsKey(name))
            return;

        cards.Add(name, new List<string>());
        logger.Log("Додано пацієнта " + name);
    }

    public void AddRecord(string name, string text)
    {
        if (!cards.ContainsKey(name))
            return;

        cards[name].Add(DateTime.Now.ToString("dd.MM.yyyy") + " " + text);
        logger.Log("Додано запис в картку пацієнта " + name);
    }

    // якщо пацієнта немає то повертається пустий рядок
    public string FindCard(string name)
    {
        if (!cards.ContainsKey(name))
            return "";

        string result = "Картка пацієнта: " + name + "\n";
        if (cards[name].Count == 0)
            result += "Записів ще немає\n";

        for (int i = 0; i < cards[name].Count; i++)
            result += (i + 1) + ". " + cards[name][i] + "\n";

        logger.Log("Пошук картки пацієнта " + name);
        return result;
    }
}
