public class Person
{
    // pouze pro cteni
    public readonly string Name;
    //pokud to bude vlastnost a vynecham set, tak je to stejny jak readonly (ale nesmi byt v get nic)
    //!!! init
    /*
    public string Name
    {
        get;
        init;
    }
    */
    //public required int Age {get; set;}
    public int Age {get; set;}

    public Person(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public virtual void PrintInfo()
    {
        Console.WriteLine($"{Name} ({Age})");
    }
}

