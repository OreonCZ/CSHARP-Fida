
using WarehouseSystem.Models;

public class GlasswareItem : Item, IFragile
{

    public GlasswareItem(string name, int weight, Dimensions? dimensions, DateTime dateTime) 
    : base(name, weight, dimensions, dateTime)
    {}

    public void HandleCarefully()
    {
        string temp = $"POZOR: Sklo {Name} – zacházejte opatrně!";
        Console.WriteLine(temp);
    }
}