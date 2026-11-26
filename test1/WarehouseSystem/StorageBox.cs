namespace WarehouseSystem;

public class StorageBox<T> : IStorageBox where T : Item
{
    public string BoxCode { get; }
    private List<T> _items = new List<T>();

    public StorageBox(string boxCode){
        BoxCode = boxCode;
    }

    public void Add(T item)
    {
        _items.Add(item);
    }

    public List<TTarget> GetItems<TTarget>()
    {
        List<TTarget> tempItems = new List<TTarget>();

        foreach(T item in _items)
        {
            if(item is TTarget target){
                tempItems.Add(target);
            }
        }
        return tempItems;
    }

    public void InspectAllItems()
    {
        foreach(T item in _items)
        {
            if(item is IInspectable inspectable)
            {
                inspectable.Inspect();
            }
        }
    }

    public double CalculateAverageWeight(out int ignoredItemsCount)
    {
        ignoredItemsCount = 0;
        double temp = 0;
        int numberOfItems = 0;
        foreach(T item in _items)
        {
            if(item.Weight <= 0)
            {
                ignoredItemsCount++;
            }
            else temp += (double)item.Weight;
            
            numberOfItems++;
        }
        
        if(numberOfItems == ignoredItemsCount) return 0.0;
        return temp / (numberOfItems - ignoredItemsCount);
    }
}