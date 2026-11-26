using Database;
namespace Cviko3;

internal class Program
{
    static void Main(string[] args)
    {
        GenderEnum x = GenderEnum.MALE;
        Person p = new Person();
        p.Name = "test";
        p.Age = null;
        p.Gender = GenderEnum.MALE;

        PopulationDatabase pd = new PopulationDatabase();
        pd.Add(p);
        pd.Add(new Person() { Name = "Jan", Age = 40 });
        pd.Add(new Person() { Name = "Pepa", Age = null });
        pd.Add(new Person() { Name = "Janek", Age = 20 });

        Console.WriteLine(p);
    }
}
