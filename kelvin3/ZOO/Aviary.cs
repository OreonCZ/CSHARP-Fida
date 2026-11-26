public class Aviary : AnimalEnclosure<IFlyable>
{
    public Aviary(string name) : base(name){}

    public override void MakeAnimalsSound()
    {
        Console.WriteLine($"Voliéra {Name}:");
        base.MakeAnimalsSound();
    }
}