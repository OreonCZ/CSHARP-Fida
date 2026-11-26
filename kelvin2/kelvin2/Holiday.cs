public class Holiday : Event, IAttendees
{
    private string? _location;
    public string Location
    {
        get {
            // ternarni operator
            // pokud je null nebo mezera, tak napise "Nezname misto", a jinak else tu lokaci
            return string.IsNullOrWhiteSpace(_location) ? "Neznámé místo" : _location;
        }
        set { _location = value; }
    }

    // ===================================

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

    public Holiday(string name, DateTime start, DateTime end, string location = null, Attendee[] attendees = null) 
        : base(name, start, end)
    {
        Location = location;
        Attendees = attendees;
    }

    public override DateTime? GetReminderTime()
    {
        return null;
    }

    public override string ToString()
    {
        return $"{base.ToString()} ({Location})";
    }
}