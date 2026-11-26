
public class People
{
    /*
    public Human[] humans;

    public People(Human[] humans)
    {
        this.humans = humans;
    }
    */

    public List<Human> Members { get; } = new List<Human>();


    // muze to mit pravidla
    public void AddMember(Human human)
    {
        if(Members.Count >= 10)
        {
            Console.WriteLine("Cannot add more than 10 members.");
            return;
        }
        Members.Add(human);
    }

    public void IntroduceAll()
    {
        foreach (var person in Members)
        {
            // Tady zafunguje polymorfismus:
            // Pokud je to HomoSapiens, zavolá se jeho přepsaná metoda s "Ooga booga".
            // Pokud je to běžný Human, zavolá se standardní verze.
            person.Whoami();
        }
    }

    public override string ToString()
    {
        return $"People group with {Members.Count} members.";
    }
}
