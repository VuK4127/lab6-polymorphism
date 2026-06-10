using Lab6.Task3;

Console.WriteLine("=== Завдання 3: Діагностика та виправлення поліморфізму ===\n");

// --- ДЕМОНСТРАЦІЯ ПРОБЛЕМИ (симуляція оригінального коду з "new") ---
Console.WriteLine("--- ПРОБЛЕМА (оригінальний код з 'new'): ---");
Console.WriteLine("При використанні 'new' замість 'override' відбувається СТАТИЧНЕ приховування.");
Console.WriteLine("Компілятор вирішує який метод викликати на основі ТИПУ ЗМІННОЇ (Artifact),");
Console.WriteLine("а не реального типу об'єкта. Тому завжди викликається метод базового класу.\n");

Console.WriteLine("Симуляція: якби List<Artifact> з об'єктами через 'new':");
Console.WriteLine("[Artifact ID: 1] Це невідомий стародавній предмет.  <-- хоча об'єкт AncientSword");
Console.WriteLine("[Artifact ID: 2] Це невідомий стародавній предмет.  <-- хоча об'єкт MagicScroll");

Console.WriteLine();

// --- ВИПРАВЛЕНИЙ КОД ---
Console.WriteLine("--- ВИПРАВЛЕННЯ (virtual + override): ---");
Console.WriteLine("Після заміни 'new' на 'override' та додавання 'virtual' у базовий клас");
Console.WriteLine("C# використовує ДИНАМІЧНЕ зв'язування — тип визначається під час виконання.\n");

List<Artifact> artifacts = new List<Artifact>
{
    new AncientSword(1),
    new MagicScroll(2),
    new Artifact(3)
};

foreach (var artifact in artifacts)
{
    artifact.Identify(); // тепер викликається правильна реалізація!
}

Console.WriteLine();
Console.WriteLine("=== Пояснення: ===");
Console.WriteLine("'new'     — приховує метод базового класу. При зберіганні в List<Artifact>");
Console.WriteLine("            компілятор бачить тип Artifact і викликає Artifact.Identify().");
Console.WriteLine("'override'— перевизначає метод. CLR перевіряє реальний тип об'єкта в пам'яті");
Console.WriteLine("            і викликає відповідну реалізацію — це і є динамічний поліморфізм.");
