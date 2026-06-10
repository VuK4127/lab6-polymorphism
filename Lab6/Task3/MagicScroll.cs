namespace Lab6.Task3;

public class MagicScroll : Artifact
{
    public MagicScroll(int id) : base(id) { }

    // Виправлення: замінено "new" на "override"
    public override void Identify()
    {
        Console.WriteLine("[Magic Scroll] Це сувій з закляттям вогню.");
    }
}
