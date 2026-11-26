namespace doucko1New;


class Program
{
    static void Main(string[] args)
    {
        var people = new People();
        var petr = new Human("Petr", "Svetr", 67);

        Console.WriteLine(petr);
        var popisObjektu = petr.ToString();
        Console.WriteLine(popisObjektu);

        // nema to presnejsi pravidla
        // people.Members.Add(petr);
        people.AddMember(petr);


        Console.WriteLine("-----");

        var jana = new HomoSapiens("Bludka", "Kytka", 1);
        var karel = new HomoSapiens("Varel", "Ooga", 69);
        people.AddMember(jana);
        people.AddMember(karel);

        people.IntroduceAll();

        // nejde protoze je to record, ale jde to obejit, pokud se udela metoda Whoami() v recordu
        // karel.Whoami();
    }
}
