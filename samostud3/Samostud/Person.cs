

public class Person
{
    public string Name { get; set; }
    public int? Age { get; set; }
    public GenderEnum? GenderEnum { get; set; }
    public bool IsAdult { get; private set; }


    public Person(string name, int? age = null, GenderEnum? genderEnum = null){
        Name = name;
        if(age < 150 && age > 0) Age = age;
        GenderEnum = genderEnum;

        IsAdult = age >= 18;
    }

    public override string ToString()
    {
        return $"{GenderEnum} || {Name} ({Age})";
    }
}