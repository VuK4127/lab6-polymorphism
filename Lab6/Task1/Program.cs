using Lab6.Task1;

Console.WriteLine("=== Завдання 1: Транспортні засоби ===\n");

List<Vehicle> vehicles = new List<Vehicle>
{
    new Car("Toyota Corolla", 180),
    new Bicycle("Trek FX3", 35),
    new Airplane("Boeing 737", 850)
};

Console.WriteLine("-- Демонстрація поліморфізму (метод Move) --");
foreach (var vehicle in vehicles)
{
    vehicle.Move();
}

Console.WriteLine("\n-- Демонстрація інтерфейсу IRefuelable --");
foreach (var vehicle in vehicles)
{
    if (vehicle is IRefuelable refuelable)
    {
        refuelable.Refill();
    }
}
