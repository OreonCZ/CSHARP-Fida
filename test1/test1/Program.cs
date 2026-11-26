namespace test1;

using WarehouseSystem;
using WarehouseSystem.Models;

enum ItemsEnum
{
    ELECTRONICS,
    BOOK,
    GLASSWARE
}

class Program
{
    static void Processing(string headerLine, string nameLine, string dataLine, Warehouse warehouse)
    {
        // ELECTRONICS:BOX-101
        string[] headerParts = headerLine.Split(':');
        string itemType = headerParts[0];
        string boxCode = headerParts[1];

        IStorageBox box;
        try
        {
            box = warehouse[boxCode];
        }
        catch (BoxNotFoundException)
        {
            box = new StorageBox<Item>(boxCode);
            warehouse[boxCode] = box;
        }

        string[] dataParts = dataLine.Split(';');

        if (itemType == ItemsEnum.ELECTRONICS.ToString())
        {
            int weight = int.Parse(dataParts[0]);
            Dimensions? dimensions = Dimensions.Parse(dataParts[1]);
            int warranty = int.Parse(dataParts[2]);
            DateTime dateTime = DateTime.Parse(dataParts[3]);

            ElectronicsItem item = new ElectronicsItem(nameLine, weight, dimensions, dateTime, warranty);
            StorageBox<Item> storageBox = (StorageBox<Item>)box;
            storageBox.Add(item);
        }
        else if (itemType == ItemsEnum.BOOK.ToString())
        {
            int weight = int.Parse(dataParts[0]);
            Dimensions? dimensions = Dimensions.Parse(dataParts[1]);
            string author = dataParts[2];
            DateTime deliveryDate = DateTime.Parse(dataParts[3]);

            BookItem item = new BookItem(nameLine, weight, dimensions, deliveryDate, author);
            StorageBox<Item> storageBox = (StorageBox<Item>)box;
            storageBox.Add(item);
        }
        else if (itemType == ItemsEnum.GLASSWARE.ToString())
        {
            int weight = int.Parse(dataParts[0]);
            Dimensions? dimensions = Dimensions.Parse(dataParts[1]);
            DateTime deliveryDate = DateTime.Parse(dataParts[2]);

            GlasswareItem item = new GlasswareItem(nameLine, weight, dimensions, deliveryDate);
            StorageBox<Item> storageBox = (StorageBox<Item>)box;
            storageBox.Add(item);
        }
    }

    static void Parse1(string txt, Warehouse warehouse)
    {
        string[] lines = txt.Replace("\r", "").Split("\n", StringSplitOptions.RemoveEmptyEntries);

        for (int i = 0; i < lines.Length; i += 3)
        {
            string headerLine = lines[i];
            string nameLine = lines[i + 1];
            string dataLine = lines[i + 2];

            Processing(headerLine, nameLine, dataLine, warehouse);
        }
    }

    static void Parse2(string txt, Warehouse warehouse)
    {
        using StringReader reader = new StringReader(txt);
        string? headerLine;

        while ((headerLine = reader.ReadLine()) != null)
        {
            if (string.IsNullOrWhiteSpace(headerLine)) continue;

            string nameLine = reader.ReadLine()!;
            string dataLine = reader.ReadLine()!;

            Processing(headerLine, nameLine, dataLine, warehouse);
        }
    }

    // Rozdělíme text podle dvojitého odřádkování na jednotlivé záznamy
    static void Parse3(string txt, Warehouse warehouse)
    {
        string[] recordBlocks = txt.Replace("\r", "").Split(new[] { "\n\n" }, StringSplitOptions.RemoveEmptyEntries);

        foreach (string block in recordBlocks)
        {
            string[] blockLines = block.Split('\n', StringSplitOptions.RemoveEmptyEntries);

            string headerLine = blockLines[0];
            string nameLine = blockLines[1];
            string dataLine = blockLines[2];

            Processing(headerLine, nameLine, dataLine, warehouse);
        }
    }

    // NEJLEPSI IMO
    static void Parse4(string txt, Warehouse warehouse)
    {
        string[] lines = txt.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        int index = 0;

        while (index < lines.Length)
        {
            string headerLine = lines[index++]; // Přečte lines[index] a posune index o +1
            string nameLine = lines[index++];   // Přečte další a posune o +1
            string dataLine = lines[index++];   // Přečte další a posune o +1

            Processing(headerLine, nameLine, dataLine, warehouse);
        }
    }


    static void Main(string[] args)
    {
        Console.WriteLine();
        Warehouse warehouse = new Warehouse();

        try
        {
            // Použití SETTERU indexeru (přidání nebo nahrazení)
            warehouse["BOX-101"] = new StorageBox<Item>("BOX-101");

            // Použití GETTERU indexeru (čtení)
            IStorageBox box = warehouse["BOX-101"];
            Console.WriteLine($"Nalezen box: {box.BoxCode}");

            // Pokus o přečtení neexistujícího boxu -> vyhodí vlastní výjimku
            IStorageBox missingBox = warehouse["BOX-999"];
        }
        catch (BoxNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }


        string txt = File.ReadAllText(args[0]);


        //Parse1(txt, warehouse);
        //Parse2(txt, warehouse);
        //Parse3(txt, warehouse);
        Parse4(txt, warehouse);


        // 1. KONTROLA POLOŽEK V BOXU BOX-101
        Console.WriteLine("KONTROLA POLOŽEK V BOXU BOX-101:");
        Console.WriteLine("----------");
        IStorageBox box101 = warehouse["BOX-101"];
        box101.InspectAllItems();
        Console.WriteLine();

        // 2. KŘEHKÉ POLOŽKY V CELÉM SKLADU
        Console.WriteLine("KŘEHKÉ POLOŽKY V CELÉM SKLADU:");
        Console.WriteLine("----------");
        // Získání všech boxů a vytažení IFragile
        IStorageBox box1 = warehouse["BOX-101"];
        IStorageBox box2 = warehouse["BOX-102"];

        foreach (IFragile fragile in box1.GetItems<IFragile>())
        {
            fragile.HandleCarefully();
        }
        foreach (IFragile fragile in box2.GetItems<IFragile>())
        {
            fragile.HandleCarefully();
        }
        Console.WriteLine();

        // 3. BUDOUCÍ DORUČENÍ
        Console.WriteLine("BUDOUCÍ DORUČENÍ:");
        Console.WriteLine("----------");
        List<Item> allItems = new List<Item>();
        allItems.AddRange(box1.GetItems<Item>());
        allItems.AddRange(box2.GetItems<Item>());

        foreach (Item item in allItems)
        {
            if (item.IsUpcomingDelivery)
            {
                Console.WriteLine($"{item} - doručení: {item.DeliveryDate}");
            }
        }
        Console.WriteLine();

        // 4. STATISTIKA BOXU BOX-101
        Console.WriteLine("STATISTIKA BOXU BOX-101:");
        Console.WriteLine("----------");
        StorageBox<Item> typedBox101 = (StorageBox<Item>)box101;
        double avg = typedBox101.CalculateAverageWeight(out int ignoredCount);
        Console.WriteLine($"Průměrná hmotnost: {avg}g (Ignorováno položek: {ignoredCount})");
        Console.WriteLine();

    }
    
}
