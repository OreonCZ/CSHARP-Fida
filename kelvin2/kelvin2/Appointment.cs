public class Appointment : Event
{
    public Appointment(string name, DateTime start, DateTime end) 
        : base(name, start, end){}

    public override DateTime? GetReminderTime()
    {
        DateTime temp = Start.AddMinutes(-30);
        return temp;
    }
}