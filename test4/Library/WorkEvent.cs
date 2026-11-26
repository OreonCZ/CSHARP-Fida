
public class WorkEvent : Event
{
    public string Place { get; set; }

    public WorkEvent(string id, string name, string dateTimeText, int? duration, string place) 
    : base(id, name, dateTimeText, duration)
    {
        Place = place;
    }

    public override string ToString()
    {

        string parent = base.ToString();
        return parent + $"\nMísto: {Place}";
    }
}