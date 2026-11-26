using System.Globalization;

namespace test4;

class Program
{
    static void Main(string[] args)
    {
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        string txt = File.ReadAllText("data.txt");


        //var calendar = ; // TODO: vytvořte instanci kalendáře
        var calendar = new Calendar<Event>();

        // TODO: zde naplňte kalendář událostmi.
        string[] lines = txt.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
    
        int i = 1;
        while (i < lines.Length)
        {
            string[] rows = lines[i].Split(",");

                string id = rows[1];
                string name = rows[2];
                string dateTimeText = rows[3];
                int? duration = int.TryParse(rows[4], out int parsed) ? parsed : null;

            if (rows[0] == "Pracovní")
            {
                string place = rows[5];
                calendar.Add(new WorkEvent(id, name, dateTimeText, duration, place));
            }

            else if (rows[0] == "Osobní")
            {
                string contact = rows[7];
                calendar.Add(new PersonalEvent(id, name, dateTimeText, duration, contact));
            }

            else if (rows[0] == "Online")
            {
                string url = rows[6];
                calendar.Add(new PersonalEvent(id, name, dateTimeText, duration, url));
            }

            i++;
        }


        Console.WriteLine("Všechny události:");
        Console.WriteLine("---------------------");
        calendar.Print();

        Console.WriteLine();


        Console.WriteLine("Názvy událostí podle ID:");
        Console.WriteLine("---------------------");
        string[] ids = new string[] {
        "E003",
        "E005",
        "E015"
    };

        foreach (string id in ids)
        {
            // TODO: zde volejte metodu pro nalezení události po... // (oříznuto)
            try
            {
                Console.WriteLine($"{id}: {calendar.ReturnName(id)}");
            }
            catch (EventNotFoundException)
            {
                Console.WriteLine($"{id}: udalost nebyla nalezena");
            }
        }


        Console.WriteLine();

        Console.WriteLine("Online události:");
        Console.WriteLine("---------------------");
        var onlineEvents = calendar.ToCalendar<OnlineEvent>(); // TODO: zde zavolejte metodu "ToCa... // (oříznuto)
        onlineEvents.Print();
    }
}
