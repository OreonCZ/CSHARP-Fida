namespace kelvin1;

class Program
{
    static void Main(string[] args)
    {
        string csv = File.ReadAllText(args[0]);
        Employee[] employees = Employee.ParseEmployee(csv);
        
        Console.WriteLine("Průměrný věk: " + Employee.AvgEmployeeAge(employees, out int ignored));
        Console.WriteLine("Zaměstnanců s neznámým věkem: " + ignored);

        Console.WriteLine();

        int found = 0;
        foreach(Employee emp in employees)
        {
            //Console.WriteLine($"DEBUG: || {emp.Name}, {emp.Income}, {emp.IsActive}");
            if(emp.Income > 30000 && emp.IsActive == true && (!emp.PhoneNumber.HasValue 
                || emp.PhoneNumber.Value.CountryCode != "+421")){
                found++;
                Console.WriteLine(emp);
            }
        }
        if(found == 0) Console.WriteLine("Žádný zaměstnanec neodpovídá filtru.");

        //Console.WriteLine(Employee.AvgEmployeeAge(employees, out int ignored) + " " + ignored);

    }
}
