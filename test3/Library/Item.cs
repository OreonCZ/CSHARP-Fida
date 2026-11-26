namespace Library;

public abstract class Item : IComparable<Item>
{
    public string Name { get; }
    public string BoxCode { get; }

    public Item(string name, string boxCode)
    {
        Name = name;
        BoxCode = boxCode;
    }


    public int CompareTo(Item? other)
    {
        if(other == null) return 1;

        int result = Name.CompareTo(other.Name);
        if(result == 0)
        {
            return BoxCode.CompareTo(other.BoxCode);
        }

        return result;
    }
}
