using DoctorCards.Library;

namespace DoctorCards.App;

// модуль для роботи з пацієнтами
public class PatientsModule
{
    public void AddPatient()
    {
        Console.Write("ПІБ пацієнта: ");
        string? name = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(name))
            return;
        name = name.Trim();

        DbManager db = DbManager.GetInstance();

        if (db.FindCard(name) != "")
        {
            Console.WriteLine("Такий пацієнт вже є в картотеці");
            return;
        }

        db.AddPatient(name);
        Console.WriteLine("Пацієнта додано");
    }
}
