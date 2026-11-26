namespace Cviko2;

class Program
{
    static void Main(string[] args)
    {
        ParseClass parseInt = new ParseClass();

        Console.WriteLine("Zadej string");
        string? number = Console.ReadLine();
        Console.WriteLine(number);

        int parsedValue = parseInt.ParseInt(number);
        Console.WriteLine(parsedValue);

        int? parseOrNull = parseInt.ParseIntOrNull(number);
        Console.WriteLine(parseOrNull);

        bool parseDone = parseInt.TryParseInt(number);
        Console.WriteLine(parseDone);

        //int kdo;
        Console.WriteLine("...");
        bool parseDoneOther = parseInt.TryParseInt(number, ParseIntOption.NONE, out int kdo);
        Console.WriteLine(parseDoneOther);
        Console.WriteLine(kdo);


    }
}