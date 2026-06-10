namespace Lab6.Task3.Original;

// ОРИГІНАЛЬНИЙ КОД (з помилкою) — для демонстрації проблеми
public class Artifact
{
    private int id;

    public Artifact(int id)
    {
        this.id = id;
    }

    // Проблема: метод НЕ оголошений як virtual
    // Тому нащадки не можуть його перевизначити через override
    public void Identify()
    {
        Console.WriteLine($"[Artifact ID: {id}] Це невідомий стародавній предмет.");
    }
}
