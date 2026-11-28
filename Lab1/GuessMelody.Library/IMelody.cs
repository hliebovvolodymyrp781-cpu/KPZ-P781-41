namespace GuessMelody.Library;

// Абстрактний продукт 1: мелодія, яку треба вгадати.
public interface IMelody
{
    // Назва мелодії (правильна відповідь).
    string Title { get; }

    // Автор або виконавець.
    string Author { get; }

    // Варіанти відповіді, які бачить гравець.
    IReadOnlyList<string> Options { get; }

    // Номер правильного варіанта (нумерація з 1).
    int CorrectOption { get; }

    // "Програє" фрагмент мелодії: повертає його текстовий опис.
    string Play();
}
