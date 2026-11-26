using Library;

namespace test3;


public class Program {
public static void Main(string[] args)
{
    // Načtení dat ze souboru (args[0])
    Warehouse warehouse = Warehouse.LoadFromFile(args[0]);

    // Vypíše všechny krabice a jejich položky
    Console.WriteLine("--- Všechny krabice ---");
    warehouse.PrintAllBoxes();

    Console.WriteLine("\n--- Prošlé potraviny ---");
    foreach (var food in warehouse.GetExpiredFood())
    {
        Console.WriteLine(food);
    }

    Console.WriteLine("\n--- Hledání krabice 'B1' ---");
    Box<Item> box = warehouse.GetBox("B1");
    if (box != null)
    {
        foreach (var item in box.GetItems())
        {
            Console.WriteLine(item);
        }
    }

    Console.WriteLine("\n--- Seřazené položky v krabici 'B1' ---");
    if (box != null)
    {
        foreach (var item in box.GetSortedItems())
        {
            Console.WriteLine(item);
        }
    }
}
}