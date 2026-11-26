
using System.Text;
using Library;

public class FoodItem : Item 
{
    public DateTime ExpirationDate { get; set; }
    public int Weight { get; set; }


    public FoodItem(string name, string boxCode, DateTime expirationDate, int weight) 
    : base(name, boxCode)
    {
        Weight = weight;
        ExpirationDate = expirationDate;
    }

    public bool IsExpired()
    {
        // < starsi
        // > vice v budoucnosti
        return ExpirationDate < DateTime.Today;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Name:" + Name);
        sb.Append("\nExpiration:" + ExpirationDate);
        sb.Append("\nWeight:" + Weight);
        sb.Append("\nBoxCode:" + BoxCode);
        return sb.ToString();
    }
}