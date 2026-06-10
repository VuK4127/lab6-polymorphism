namespace Lab6.Task2;

public class Bush : Plant
{
    public bool ProducesBerries { get; set; }

    public Bush(string name, double waterConsumption, bool producesBerries)
        : base(name, waterConsumption)
    {
        ProducesBerries = producesBerries;
    }

    public override void GrowthCycle()
    {
        string berryInfo = ProducesBerries ? "→ цвітіння → утворення ягід → дозрівання" : "→ декоративне листя";
        Console.WriteLine($"[Кущ] {Name}: проростання → розгалуження пагонів → формування куща {berryInfo} → зимовий спокій.");
    }

    public override void Water()
    {
        Console.WriteLine($"[Кущ] {Name} поливається {WaterConsumptionPerDay} л/день у прикореневу зону.");
    }
}
