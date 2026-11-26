

public class Address
{
    public string City {get; set;}
    public string Street {get; set;}
}

public class Contact
{
    public string Email { get; set; }
    public string Phone { get; set; }
}

public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public Address Address { get; set; }
    
    public string[] Skills { get; set; }
    public Contact[] Contacts { get; set; }
}