public interface IAttendees
{
    // v interface musi byt promenne VZDY VLASTNOSTI
    Attendee[] Attendees { get; set; }
}

public class Attendee
{
    public readonly string Name;

    public Attendee(string name)
    {
        Name = name;
    }


    // ----------------------
    public static Attendee[] ParseAttendees(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
        {
            return Array.Empty<Attendee>();
        }

        return line.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(name => new Attendee(name.Trim())).ToArray();
    }
    // -----------------------

    public override string ToString()
    {
        return $"{Name}";
    }
}