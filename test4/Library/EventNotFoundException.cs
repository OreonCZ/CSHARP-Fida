
public class EventNotFoundException : Exception
{
    public EventNotFoundException(string id) : base($"Event '{id}' not found"){}
}