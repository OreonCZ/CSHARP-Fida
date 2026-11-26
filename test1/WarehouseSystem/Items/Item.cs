using WarehouseSystem.Models;

public abstract class Item
{
    public string Name { get; }
    public int Weight { get; set; }
    public Dimensions? Dimensions { get; set; }
    
    public bool IsUpcomingDelivery { 
        get {
            return DeliveryDate > new DateTime(2026, 11, 15, 12, 0, 0);
        }
    }
    public DateTime DeliveryDate { get; set; }


    
    public Item(string name, int weight, Dimensions? dimensions, DateTime deliveryDate)
    {
        Name = name;
        Weight = weight;
        Dimensions = dimensions;
        DeliveryDate = deliveryDate;
    }

    public override string ToString()
    {
        string volumeText = Dimensions.HasValue ? $"{Dimensions.Value.CalculateVolume()} cm³" : "neznámý";
        string tmp = $"{Name} ({Weight}g, objem: {volumeText})";
        return tmp;
    }
}