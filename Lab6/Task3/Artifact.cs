namespace Lab6.Task3;

// ВИПРАВЛЕНИЙ КОД — додано ключове слово virtual
public class Artifact
{
    private int id;

    public Artifact(int id)
    {
        this.id = id;
    }

    // Виправлення: додано virtual — тепер нащадки можуть перевизначити метод
    public virtual void Identify()
    {
        Console.WriteLine($"[Artifact ID: {id}] Це невідомий стародавній предмет.");
    }
}
