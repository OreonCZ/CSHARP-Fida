using ZOO;

public class Duck : Animal, ISwimmable, IBird, IFlyable
{
    public Duck(string name) : base(name){}

    public void Swim()
    {
        Console.WriteLine($"Kachna {Name} plave.");
    }

    public void Fly()
    {
        Console.WriteLine($"Kachna {Name} letí.");
    }

    public void MakeSound()
    {
        Console.WriteLine($"Kachna {Name}: kvak, kvak");
    } 
}