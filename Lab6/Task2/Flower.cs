namespace Lab6.Task2;

public class Flower : Plant
{
    public string Color { get; set; }

    public Flower(string name, double waterConsumption, string color)
        : base(name, waterConsumption)
    {
        Color = color;
    }

    public override void GrowthCycle()
    {
        Console.WriteLine($"[Квітка] {Name} ({Color}): проростає насіння → з'являються листки → формується бутон → розцвітає квітка → запилення → опадання пелюсток.");
    }

    public override void Water()
    {
        Console.WriteLine($"[Квітка] {Name} поливається обережно {WaterConsumptionPerDay} л/день, уникаючи потрапляння на пелюстки.");
    }
}
