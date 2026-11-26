namespace cviceni5;

class Program
{
    static void Main(string[] args)
    {
        // kvuli tomu required tam je ten Age
        //Person person = new Person("Jan", 21){ Age = 5 };
        Person person = new Person("Jan", 21);

        Employee e1 = null;
        Employee e2 = null;
        if(e1 == e2){ Console.WriteLine("Maji stejny plat"); }

        Employee employee = new Worker("Pepa", 50){HoursWorked = 20};

        Console.WriteLine("Hello, World!");
    }
}
