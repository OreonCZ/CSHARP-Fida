
public class PersonalEvent : Event
{
    public string Contact { get; set; }

    public PersonalEvent(string id, string name, string dateTimeText, int? duration, string contact) 
    : base(id, name, dateTimeText, duration)
    {
        Contact = contact;
    }

    public override string ToString()
    {

        string parent = base.ToString();
        return parent + $"\nKontakt: {Contact}";
    }
}