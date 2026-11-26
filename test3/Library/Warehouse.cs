using Library;

public class Warehouse
{
    private List<Box<Item>> _boxes = new List<Box<Item>>();


    public void AddBox(Box<Item> box)
    {
        _boxes.Add(box);
    }

    public Box<Item>? GetBox(string boxCode)
    {
        foreach(Box<Item> box in _boxes)
        {
            if(box.BoxCode.CompareTo(boxCode) == 0) return box;
        }

        return null;
    }

    public List<FoodItem> GetExpiredFood()
    {
        List<FoodItem> expFood = new List<FoodItem>();

        foreach(Box<Item> box in _boxes)
        {
            expFood.AddRange(box.GetExpiredFood());
        }
        
        return expFood;
    }

    /*
    List<FoodItem> expFood = new List<FoodItem>();

    foreach (Box<Item> box in _boxes)
    {
        foreach (Item item in box.GetItems())
        {
            // Typová kontrola `is` přetypuje prvek a hned ověří expiraci
            if (item is FoodItem food && food.IsExpired())
            {
                expFood.Add(food);
            }
        }
    }

    return expFood;
    */

    public void PrintAllBoxes()
    {
        foreach (Box<Item> box in _boxes)
        {
            Console.WriteLine($"Box: {box.BoxCode}");
            foreach (Item item in box.GetItems())
            {
                Console.WriteLine(item);
            }
        }
    }

    public static Warehouse LoadFromFile(string path)
    {
        Warehouse warehouse = new Warehouse();
        string txt = File.ReadAllText(path);
        string[] lines = txt.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < lines.Length; i += 3)
        {
            string line1 = lines[i];
            string itemType = lines[i + 1].Trim();
            string line3 = lines[i + 2];

            int lastSpace = line1.LastIndexOf(' ');
            string name = line1.Substring(0, lastSpace).Trim();
            string boxCode = line1.Substring(lastSpace + 1).Trim();

            Box<Item>? box = warehouse.GetBox(boxCode);
            if (box == null)
            {
                box = new Box<Item>(boxCode);
                warehouse.AddBox(box);
            }

            string[] parts = line3.Split(';');

            if (itemType == "FoodItem")
            {
                DateTime expDate = DateTime.Parse(parts[0].Trim());
                int weight = int.Parse(parts[1].Trim());
                box.AddItem(new FoodItem(name, boxCode, expDate, weight));
            }
            else if (itemType == "Schoolbook")
            {
                string subject = parts[0].Trim();
                int grade = int.Parse(parts[1].Trim());
                DateTime pubDate = DateTime.Parse(parts[2].Trim());
                box.AddItem(new SchoolBook(name, boxCode, subject, grade, pubDate));
            }
            else if (itemType == "PersonalCard")
            {
                string owner = parts[0].Trim();
                string rc = parts[1].Trim();
                string status = parts[2].Trim();
                box.AddItem(new PersonalCard(name, boxCode, owner, rc, status));
            }
        }

        return warehouse;
    }
}