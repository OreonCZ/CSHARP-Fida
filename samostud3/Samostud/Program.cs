namespace Samostud;

class Program
{
    static void Main(string[] args)
    {
        Person person1 = new Person("pepa", 160);
        Person person2 = new Person("pepina", 100, GenderEnum.FEMALE);
        Person person3 = new Person("Borek", 10, GenderEnum.MALE);
        Console.WriteLine(person1);
        Console.WriteLine(person1.IsAdult);

        PopulationDatabase populationDatabase = new PopulationDatabase();
        populationDatabase.Add(person1);
        populationDatabase.Add(person2);
        populationDatabase.Add(person3);

        Console.WriteLine(populationDatabase.Count());
        Console.WriteLine(populationDatabase.AdultCount());
        Console.WriteLine(populationDatabase);
        Console.WriteLine(populationDatabase.GetAverageAge());

    }
}
