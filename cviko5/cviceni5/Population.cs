public class Population
{
    private Person[] people = new Person[10];

    private int peopleCount = 0;
    public void Add(Person person)
    {
        //todo: zvetsovat pole pokud je potreba
        people[peopleCount] = person;
        peopleCount++;
    }

    public void PrintUnemployed()
    {
        for(int i = 0; i < peopleCount; i++)
        {
            Person person = people[i];
            // tim slovem is muzeme checknout jakou instanci je
            if(person is Unemployed) person.PrintInfo();
        }
    }

    public void PrintEmployeesWithSalary()
    {
        for(int i = 0; i < peopleCount; i++)
        {
            Person person = people[i];

            if(person is Employee empl)
            {
                person.PrintInfo();
                // musim to pretypovat abych dostal salary (jde to az po kontrole IS)
                // jde to taky takto
                //Console.WriteLine(((Employee) person).GetSalary());
                Console.WriteLine(empl.GetSalary());

            }
        }
    }

    public Employee GetPersonWithHighestSalary()
    {
        Employee top = null;

        for(int i = 0; i < peopleCount; i++)
        {
            Person person = people[i];

            if(person is Employee empl)
            {
                // prepsali jsme si predtim operator takze se porovnava plat
                if(top == null || top < empl)
                {
                    top = empl;
                }
            }
        }
        return top;
    }
}