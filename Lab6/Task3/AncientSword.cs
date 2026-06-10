namespace Lab6.Task3;

public class AncientSword : Artifact
{
    public AncientSword(int id) : base(id) { }

    // Виправлення: замінено "new" на "override"
    // "new" — статичне приховування методу (метод базового класу ігнорується при поліморфізмі)
    // "override" — динамічне перевизначення (правильна поведінка при поліморфізмі)
    public override void Identify()
    {
        Console.WriteLine("[Ancient Sword] Це заіржавілий меч короля.");
    }
}
