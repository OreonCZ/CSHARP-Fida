public class Pond : AnimalEnclosure<ISwimmable>
{
    public Pond(string name) : base(name){}

    public override void MakeAnimalsSound()
    {
        Console.WriteLine($"Rybník {Name}:");
        base.MakeAnimalsSound();
    }
}