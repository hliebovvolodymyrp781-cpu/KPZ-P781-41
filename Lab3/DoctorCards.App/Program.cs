using System.Text;
using DoctorCards.App;
using DoctorCards.Library;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.Unicode;

Console.WriteLine("Лабораторна робота 3. Singleton, варіант 5 - картотека лікаря");

PatientsModule patients = new PatientsModule();
CardsModule cards = new CardsModule();

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Додати пацієнта");
    Console.WriteLine("2. Додати запис в картку");
    Console.WriteLine("3. Показати картку");
    Console.WriteLine("4. Зберегти картку в файл");
    Console.WriteLine("5. Перевірити що об'єкти одні й ті самі");
    Console.WriteLine("0. Вихід");
    Console.Write("Вибір: ");

    string? choice = Console.ReadLine();
    if (choice == null || choice.Trim() == "0")
        break;

    if (choice.Trim() == "1")
        patients.AddPatient();
    else if (choice.Trim() == "2")
        cards.AddRecord();
    else if (choice.Trim() == "3")
        cards.ShowCard();
    else if (choice.Trim() == "4")
        cards.SaveCard();
    else if (choice.Trim() == "5")
    {
        DbManager db1 = DbManager.GetInstance();
        DbManager db2 = DbManager.GetInstance();
        Console.WriteLine("DbManager: " + (db1 == db2 ? "один об'єкт" : "різні об'єкти"));

        Logger log1 = Logger.GetInstance();
        Logger log2 = Logger.GetInstance();
        Console.WriteLine("Logger: " + (log1 == log2 ? "один об'єкт" : "різні об'єкти"));

        DocumentSaver saver1 = DocumentSaver.GetInstance();
        DocumentSaver saver2 = DocumentSaver.GetInstance();
        Console.WriteLine("DocumentSaver: " + (saver1 == saver2 ? "один об'єкт" : "різні об'єкти"));
    }
    else
        Console.WriteLine("Такого пункту немає");
}

Logger.GetInstance().Log("Вихід з програми");
