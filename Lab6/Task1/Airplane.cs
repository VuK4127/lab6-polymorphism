namespace Lab6.Task1;

public class Airplane : Vehicle, IRefuelable
{
    public Airplane(string brand, double speed) : base(brand, speed) { }

    public override void Move()
    {
        Console.WriteLine($"[Літак] {Brand} злітає та летить зі швидкістю {Speed} км/год.");
    }

    public void Refill()
    {
        Console.WriteLine($"[Літак] {Brand} заправляється авіаційним паливом.");
    }
}
