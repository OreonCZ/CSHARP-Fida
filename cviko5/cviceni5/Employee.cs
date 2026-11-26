public abstract class Employee : Person
{
    //public Employee() : base("Jan", 20 + 2)
    public Employee(string name, int age) 
        : base(name, age)
    {
        
    }

    public abstract double GetSalary();

    // dedici Employee budou moct menit co to dela
    public virtual double GetBonus(){ return 0; }

    
    public static bool operator==(Employee x, Employee y)
    {
        // pokud tam misto 'is' bude == tak nastane stack overflow
        if(x is null && y is null) { return true; }
        if(x is null || y is null) { return false; }
        return x.GetSalary() == y.GetSalary();
    }
    public static bool operator!=(Employee x, Employee y)
    {
        return !(x == y);
    }


    public static bool operator <(Employee x, Employee y)
    {
        if(x is null || y is null) { return false; }
        return x.GetSalary() < y.GetSalary();
    }
    public static bool operator >(Employee x, Employee y)
    {
        if(x is null || y is null) { return false; }
        return x.GetSalary() > y.GetSalary();
    }
}