using Library;

public class Box<T> where T : Item
{
    public string BoxCode { get; set; }
    public List<T> Items { get; set; } = new List<T>();

    public Box(string boxCode)
    {
        BoxCode = boxCode;
    }

    public void AddItem(T item)
    {
        if(BoxCode.CompareTo(item.BoxCode) != 0)
        {
            throw new InvalidOperationException
            ($"Položka s kódem krabice '{item.BoxCode}' nepatří do krabice '{BoxCode}'.");
        }
        Items.Add(item);
    }

    public List<T> GetItems()
    {
        return Items;
    }

    public List<T> GetSortedItems()
    {
        List<T> sorted = new List<T>();

        sorted.Sort();
        return sorted;
    }

    public List<FoodItem> GetExpiredFood()
    {
    List<FoodItem> result = new List<FoodItem>();

    foreach (T item in Items)
    {
        if (item is FoodItem food && food.IsExpired())
        {
            result.Add(food);
        }
    }
    return result;
        
    }
}