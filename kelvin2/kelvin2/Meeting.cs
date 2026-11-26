public class Meeting: Event, IAttendees
{
    private Attendee[]? _attendees;
    public Attendee[] Attendees
    {
        get {
            // vrati _attendees pokud neni null, ale pokud je null tak vrati vyraz v pravo (prazdne pole)
            return _attendees ?? Array.Empty<Attendee>();
        }
        set { _attendees = value; }
    }

    // ===================================

    public Meeting(string name, DateTime start, DateTime end, Attendee[] attendees) 
        : base(name, start, end)
    {
        Attendees = attendees;
    }


    public override DateTime? GetReminderTime()
    {
        int extraValue = 0;
        foreach(Attendee att in Attendees)
        {
            extraValue += 10; 
        }
        DateTime temp = Start.AddMinutes(-30 - extraValue);
        return temp;
    }
}