using ZOO;

public class Catfish : Animal, ISwimmable
{
    public Catfish(string name) : base(name){}

    public void Swim()
    {
        Console.WriteLine($"Sumec {Name} plave.");
    }
}