namespace Lab6.Task2;

public abstract class Plant
{
    public string Name { get; set; }
    public double WaterConsumptionPerDay { get; set; } // літрів на день

    public Plant(string name, double waterConsumption)
    {
        Name = name;
        WaterConsumptionPerDay = waterConsumption;
    }

    public abstract void GrowthCycle();

    public virtual void Water()
    {
        Console.WriteLine($"[{Name}] Поливається {WaterConsumptionPerDay} л/день.");
    }

    public override string ToString() => $"{Name} (потреба у воді: {WaterConsumptionPerDay} л/день)";
}
