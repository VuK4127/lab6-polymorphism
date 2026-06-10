using Lab6.Task2;

Console.WriteLine("=== Завдання 2 (Варіант 13): Рослини ===\n");

List<Plant> plants = new List<Plant>
{
    new Flower("Троянда", 0.5, "червона"),
    new Tree("Дуб звичайний", 50.0, 25.0),
    new Bush("Смородина чорна", 3.0, true)
};

Console.WriteLine("-- Цикли росту рослин --");
foreach (var plant in plants)
{
    plant.GrowthCycle();
    Console.WriteLine();
}

Console.WriteLine("-- Споживання води --");
foreach (var plant in plants)
{
    plant.Water();
}
