
using WarehouseSystem.Models;

public class ElectronicsItem : Item, IFragile, IInspectable
{
    public int WarrantyMonths { get; set; }

    public ElectronicsItem(string name, int weight, Dimensions? dimensions, DateTime dateTime, int warrantyMonths) 
    : base(name, weight, dimensions, dateTime)
    {
        WarrantyMonths = warrantyMonths;
    }

    public void HandleCarefully()
    {
        string temp = $"POZOR: Křehká elektronika {Name} s zárukou {WarrantyMonths} měsíců!";
        Console.WriteLine(temp);
    }

    public void Inspect()
    {
        string temp = $"Kontrola elektroniky {Name} dokončena.";
        Console.WriteLine(temp);
    }
    
}