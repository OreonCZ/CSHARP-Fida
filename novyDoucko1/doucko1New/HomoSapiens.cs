
public class HomoSapiens : Human
{
    // konstruktor potomka, ktery vola konstruktor rodicovske tridy
    public HomoSapiens(string name, string surname, int value) : base(name, surname, value){}

    public override void Whoami()
    {
        Console.WriteLine($"Ooga {Name} {Surname} booga {Value}");
    }
}