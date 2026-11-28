using System.Text;
using TestBlanks.Library;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("Лабораторна робота 2. Фабричний метод, варіант 5");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("Який бланк показати?");
    Console.WriteLine("1. Бланк з однією відповіддю");
    Console.WriteLine("2. Бланк з декількома відповідями");
    Console.WriteLine("3. Бланк так або ні");
    Console.WriteLine("0. Вихід");
    Console.Write("Вибір: ");

    string? choice = Console.ReadLine();
    if (choice == null || choice.Trim() == "0")
        break;

    TestBlank? blank = null;

    if (choice.Trim() == "1")
    {
        blank = new SingleAnswerBlank();
        blank.Title = "Скільки буде 2 + 2?";
        blank.AddAnswer("3");
        blank.AddAnswer("4");
        blank.AddAnswer("5");
    }
    else if (choice.Trim() == "2")
    {
        blank = new MultiAnswerBlank();
        blank.Title = "Які з цих мов є мовами програмування?";
        blank.AddAnswer("C#");
        blank.AddAnswer("HTML");
        blank.AddAnswer("Python");
        blank.AddAnswer("Java");
    }
    else if (choice.Trim() == "3")
    {
        blank = new YesNoBlank();
        blank.Title = "C# - це мова програмування?";
        blank.AddAnswer("Так");
        blank.AddAnswer("Ні");
    }

    if (blank == null)
    {
        Console.WriteLine("Такого бланку немає");
        continue;
    }

    Console.WriteLine();
    blank.Show();

    Console.Write("Номери відповідей через пробіл: ");
    string? line = Console.ReadLine();
    if (line == null)
        break;

    foreach (string part in line.Split(' '))
    {
        if (int.TryParse(part, out int number))
            blank.Click(number);
    }

    Console.WriteLine();
    Console.WriteLine("Після вибору:");
    blank.Show();
}
