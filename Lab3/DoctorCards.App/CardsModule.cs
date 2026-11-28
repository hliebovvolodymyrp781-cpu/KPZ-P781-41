using DoctorCards.Library;

namespace DoctorCards.App;

// модуль для роботи з картками
public class CardsModule
{
    public void AddRecord()
    {
        Console.Write("ПІБ пацієнта: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
            return;
        name = name.Trim();

        DbManager db = DbManager.GetInstance();

        if (db.FindCard(name) == "")
        {
            Console.WriteLine("Такого пацієнта немає");
            return;
        }

        Console.Write("Запис (діагноз, призначення): ");
        string? text = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(text))
            return;

        db.AddRecord(name, text.Trim());
        Console.WriteLine("Запис додано");
    }

    public void ShowCard()
    {
        Console.Write("ПІБ пацієнта: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
            return;
        name = name.Trim();

        string card = DbManager.GetInstance().FindCard(name);

        if (card == "")
            Console.WriteLine("Такого пацієнта немає");
        else
            Console.Write(card);
    }

    public void SaveCard()
    {
        Console.Write("ПІБ пацієнта: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
            return;
        name = name.Trim();

        string card = DbManager.GetInstance().FindCard(name);

        if (card == "")
        {
            Console.WriteLine("Такого пацієнта немає");
            return;
        }

        DocumentSaver saver = DocumentSaver.GetInstance();
        saver.Save(name + ".txt", card);

        Logger.GetInstance().Log("Картку пацієнта " + name + " збережено в файл");
        Console.WriteLine("Картку збережено в файл documents\\" + name + ".txt");
    }
}
