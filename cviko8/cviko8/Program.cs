using System.Text;

namespace cviko8;

class Program
{
    static void Main(string[] args)
    {
        List<Contact> contacts = new List<Contact>()
        {
            new Contact() { Name = "Jan", Age = 30, Email = "jan.csharp@vsb.cz", Weight = 85.6, IsAlive = true },
            new Contact() { Name = "Tereza", Age = 89, Email = "tereza.csharp@vsb.cz", Weight = 61, IsAlive = false },
            new Contact() { Name = "Karel", Age = null, Email = "karel.csharp@vsb.cz", Weight = 102.5, IsAlive = true },
            new Contact() { Name = "Tomáš", Age = 14, Email = "tomas.csharp@vsb.cz", Weight = 45, IsAlive = true },
        };

        SaveToCSV(contacts);
        List<Contact> contacts2 = ReadFromCSV();

        SaveToBin(contacts);
        List<Contact> contacts3 = ReadFromBin();

        Console.WriteLine("=== Načteno z CSV ===");
        foreach (Contact c in contacts2)
        {
            Console.WriteLine(c);
        }

        Console.WriteLine("\n=== Načteno z BIN ===");
        foreach (Contact c in contacts3)
        {
            Console.WriteLine(c);
        }

        Console.WriteLine("\n=== Test ===");
        Test();
    }

    private static List<Contact> ReadFromCSV()
    {
        List<Contact> contacts = new List<Contact>();
        using (FileStream fs = new FileStream("contacts.csv", FileMode.Open))
        using (StreamReader sr = new StreamReader(fs, Encoding.UTF8))
        {
            while (true)
            {
                Contact? contact = ReadSingleContact(sr);
                if (contact == null) { break; }
                contacts.Add(contact);
            }
        }

        return contacts;
    }

    private static Contact? ReadSingleContact(StreamReader sr)
    {
        string? line = sr.ReadLine();
        if (line == null) { return null; }

        string[] parts = line.Split(';');
        return new Contact()
        {
            Name = parts[0],
            Email = parts[1],
            Age = string.IsNullOrEmpty(parts[2]) ? null : int.Parse(parts[2]),
            Weight = double.Parse(parts[3]),
            IsAlive = bool.Parse(parts[4])
        };
    }

    private static void SaveToCSV(List<Contact> contacts)
    {
        using (FileStream fs = new FileStream("contacts.csv", FileMode.Create))
        using (StreamWriter sw = new StreamWriter(fs, Encoding.UTF8))
        {
            foreach (Contact c in contacts)
            {
                LoadSingleContact(c, sw);
            }
        }
    }

    private static void LoadSingleContact(Contact c, StreamWriter sw)
    {
        sw.Write(c.Name);
        sw.Write(";");
        sw.Write(c.Email);
        sw.Write(";");
        sw.Write(c.Age);
        sw.Write(";");
        sw.Write(c.Weight);
        sw.Write(";");
        sw.WriteLine(c.IsAlive);
    }

    private static List<Contact> ReadFromBin()
    {
        List<Contact> result = new List<Contact>();
        using FileStream fs = new FileStream("contacts.bin", FileMode.Open);
        using BinaryReader br = new BinaryReader(fs);

        int count = br.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            result.Add(ReadSingleContact(br));
        }
        return result;
    }

    private static Contact ReadSingleContact(BinaryReader br)
    {
        return new Contact()
        {
            Name = br.ReadString(),
            Email = br.ReadString(),
            Age = br.ReadBoolean() ? br.ReadInt32() : null,
            Weight = br.ReadDouble(),
            IsAlive = br.ReadBoolean()
        };
    }

    public static void SaveToBin(List<Contact> contacts)
    {
        using (FileStream fs = new FileStream("contacts.bin", FileMode.Create))
        using (BinaryWriter bw = new BinaryWriter(fs))
        {
            bw.Write(contacts.Count);
            foreach (Contact c in contacts)
            {
                WriteSingleContact(c, bw);
            }
        }
    }

    private static void WriteSingleContact(Contact c, BinaryWriter bw)
    {
        bw.Write(c.Name);
        bw.Write(c.Email);
        bw.Write(c.Age.HasValue);
        if (c.Age.HasValue)
        {
            bw.Write(c.Age.Value);
        }
        bw.Write(c.Weight);
        bw.Write(c.IsAlive);
    }

    private static void Test()
    {
        string txt = "Ahoj, jak se mas?";

        using (FileStream fs = new FileStream("data.bin", FileMode.Create))
        {
            using (BinaryWriter bw = new BinaryWriter(fs))
            {
                bw.Write("Ahoj");
            }
        }

        using (FileStream fs2 = new FileStream("data.txt", FileMode.Create))
        {
            using (StreamWriter sw = new StreamWriter(fs2, Encoding.UTF8, leaveOpen: true))
            {
                sw.Write(txt);
                sw.WriteLine();
                sw.WriteLine("Neco...");
            }

            fs2.Seek(0, SeekOrigin.Begin);

            using (StreamReader sr = new StreamReader(fs2, Encoding.UTF8))
            {
                while (true)
                {
                    string? line = sr.ReadLine();
                    if (line == null) { break; }
                    Console.WriteLine(line);
                }
            }
        }
    }
}