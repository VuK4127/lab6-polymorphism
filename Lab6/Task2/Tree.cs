namespace Lab6.Task2;

public class Tree : Plant
{
    public double HeightMeters { get; set; }

    public Tree(string name, double waterConsumption, double height)
        : base(name, waterConsumption)
    {
        HeightMeters = height;
    }

    public override void GrowthCycle()
    {
        Console.WriteLine($"[Дерево] {Name} ({HeightMeters}м): проростання жолудя/насіння → саджанець → активний ріст стовбура → формування крони → дозрівання (10-50 років) → плодоношення.");
    }

    public override void Water()
    {
        Console.WriteLine($"[Дерево] {Name} споживає {WaterConsumptionPerDay} л/день через кореневу систему глибиною до {HeightMeters * 0.5:F1}м.");
    }
}
