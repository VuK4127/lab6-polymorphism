namespace Lab6.Task1;

public class Car : Vehicle, IRefuelable
{
    public Car(string brand, double speed) : base(brand, speed) { }

    public override void Move()
    {
        Console.WriteLine($"[Автомобіль] {Brand} їде по дорозі зі швидкістю {Speed} км/год.");
    }

    public void Refill()
    {
        Console.WriteLine($"[Автомобіль] {Brand} заправляється на АЗС.");
    }
}
