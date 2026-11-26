
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;
namespace Database;


public class Person
{
    //public string Name; //field
    private string _name;

    //jakmile se rozepisuje get, tak musim rovnou set a naopak
    public string? Name { 
        get { return _name.ToUpper(); } 
        set { _name = value; } 
    }

    private int? _age;
    public int? Age { 
        get { return _age; } 
        set {
            if (value >= 0 && value <= 150){
                _age = value;
            }
            else { _age = null; }
        }
    }
    public GenderEnum? Gender { get; set; }

    public bool IsAdult
    {
        get
        {
            // kdyz to bude null, tak se to nastavi na 'false'
            return _age >= 18;
        }
    }

    public override string ToString()
    {
        //string str = Name + "; " + (Age == null ? "neni vyplnen" : Age) + "; " + Gender;
        //string str = $"{Name}; {(Age == null ? "neni vyplnen" : Age)}; {Gender}";
        /*
        string tmpl = "{0}; {1}; {2}";
        string str = string.Format(
            tmpl,
            Name, Age == null ? "neni vyplnen" : Age, Gender
        );
        */

        // mnohem rychlejsi nez scitani retezcu, pokud chci vykon
        StringBuilder sb = new StringBuilder();
        sb.Append(Name);
        sb.Append("; ");
        sb.Append(Age == null ? "neni vyplnen" : Age);
        sb.Append("; ");
        sb.Append(Gender);
        string str = sb.ToString();
        return str;
    }
}