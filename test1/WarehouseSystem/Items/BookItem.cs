
using WarehouseSystem.Models;

public class BookItem : Item, IInspectable
{
    public string Author {get; set;}

    public BookItem(string name, int weight, Dimensions? dimensions, DateTime dateTime, string author) 
    : base(name, weight, dimensions, dateTime)
    {
        Author = author;
    }

    public void Inspect()
    {
        string temp = $"Kniha {Name} od autora {Author} zkontrolována.";
        Console.WriteLine(temp);
    }
}