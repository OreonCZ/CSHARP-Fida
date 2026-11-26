
using System.Reflection.Metadata;
using Database;

public class PopulationDatabase()
{
    /*
        private List<Person> people = new List<Person>();
    */
    private Person[] pop = new Person[2];
    private int idx = 0;

    public void Add(Person p){
        if(idx == pop.Length)
        {
            Person[] tmp = new Person[pop.Length + 2];
            Array.Copy(pop, tmp, pop.Length);
            pop = tmp;

            // Array.Resize(ref pop, pop.Length + 2);
        }

        pop[idx] = p;
        idx++;
        //people.Add(p);
    }

    public int Count {
        get { return idx; }
    }
}