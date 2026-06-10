namespace Lab6.Task1;

public abstract class Vehicle
{
    public string Brand { get; set; }
    public double Speed { get; set; }

    public Vehicle(string brand, double speed)
    {
        Brand = brand;
        Speed = speed;
    }

    public abstract void Move();

    public override string ToString() => $"{Brand} (макс. швидкість: {Speed} км/год)";
}
