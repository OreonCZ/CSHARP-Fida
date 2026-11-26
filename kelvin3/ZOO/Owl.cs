using ZOO;

public class Owl : Animal, IBird, IFlyable
{
    public Owl(string name) : base(name){}

    public void Fly()
    {
        Console.WriteLine($"Sova {Name} letí.");
    }

    public void MakeSound()
    {
        Console.WriteLine($"Sova {Name}: húúú, húúú");
    }
}