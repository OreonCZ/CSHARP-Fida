using System.Net.Http.Headers;

public class PopulationDatabase
{
    public List<Person> People = new List<Person>();
    //public List<Person> People = new List<Person>();
    //public List<Person> People = new List<Person>();
    //public List<Person> People = new List<Person>();
    //public List<Person> People = new List<Person>();
    private int numberOfPeople;
    private int adultNumber;

    public void Add(Person person){
        People.Add(person);
        numberOfPeople++;
        if (person.IsAdult) adultNumber++;
    }

    public int Count(){
        return numberOfPeople;
    }

    public int AdultCount(){
        return adultNumber;
    }

    public int? GetAverageAge()
    {
        if(People.Count == 0) return 0;

        int? countAge = 0;
        int peopleWithAge = 0;
        foreach(Person person in People)
        {
            if (person.Age.HasValue){
                countAge += person.Age;
                peopleWithAge++;
            }
        }

        if(peopleWithAge == 0) return null;
        return countAge / peopleWithAge;
    }

    public override string ToString()
    {
        string separator = "--------------------------------\n";
        string next = string.Join("\n", People);
        return separator + next;
    }
}