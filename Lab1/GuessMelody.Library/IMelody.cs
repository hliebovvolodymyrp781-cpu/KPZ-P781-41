namespace GuessMelody.Library;

/// <summary>
/// Абстрактний продукт 1: мелодія, яку треба вгадати.
/// </summary>
public interface IMelody
{
    /// <summary>Назва мелодії (правильна відповідь).</summary>
    string Title { get; }

    /// <summary>Автор або виконавець.</summary>
    string Author { get; }

    /// <summary>Варіанти відповіді, які бачить гравець.</summary>
    IReadOnlyList<string> Options { get; }

    /// <summary>Номер правильного варіанта (нумерація з 1).</summary>
    int CorrectOption { get; }

    /// <summary>"Програє" фрагмент мелодії: повертає його текстовий опис.</summary>
    string Play();
}
