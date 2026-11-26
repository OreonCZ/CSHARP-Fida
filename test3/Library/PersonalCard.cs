
using System.Text;
using Library;

public class PersonalCard : Item 
{
    public string OwnerName { get; set; }
    public string PersonalNumber { get; set; }
    public string MaritalStatus { get; set; }


    public PersonalCard(string name, string boxCode, string ownerName, string personalNumber,
    string maritalStatus)
    : base(name, boxCode)
    {
        OwnerName = ownerName;
        PersonalNumber = personalNumber;
        MaritalStatus = maritalStatus;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("Name:" + Name);
        sb.Append("\nOwnerName:" + OwnerName);
        sb.Append("\nPersonalNumber:" + PersonalNumber);
        sb.Append("\nMaritalStatus:" + MaritalStatus);
        sb.Append("\nBoxCode:" + BoxCode);
        return sb.ToString();
    }
}