

public class Human
{
    public string Name { get; set; }
    public string Surname { get; private set; }
    public int Value { get; set; }
    //private int _Value;

    public Human(string name, string surname, int value)
    {
        Name = name;
        Surname = surname;
        Value = value;
    }

    public virtual void Whoami()
    {
        Console.WriteLine($"I am {Name} {Surname} with favorite number {Value}");
    }
    
    // pro vypis objektu, da se menit pro ruzne ucely. Napriklad by se dalo pouzit pro serializaci do JSON, XML, nebo pro logovani.
    public override string ToString()
    {
        return $"Human \t (Name: {Name}, Surname: {Surname}, Value: {Value})";
    }
        
}
