namespace Lab6.Task1;

public class Bicycle : Vehicle
{
    public Bicycle(string brand, double speed) : base(brand, speed) { }

    public override void Move()
    {
        Console.WriteLine($"[Велосипед] {Brand} рухається педалями зі швидкістю {Speed} км/год.");
    }
}
