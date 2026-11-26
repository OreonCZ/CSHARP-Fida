public class Calendar<T> where T : Event
{
    private List<T> _events = new List<T>();

    public void Add(T e){
        _events.Add(e);
    }

    public string ReturnName(string id)
    {
        foreach(T t in _events)
        {
            if(id.CompareTo(t.Id) == 0)
            {
                return t.Name;
            }
        }
        throw new EventNotFoundException(id);
    }

    public Calendar<TNew> ToCalendar<TNew>() where TNew : T
    {
        Calendar<TNew> result = new Calendar<TNew>();
        foreach (T e in _events)
        {
            if(e is TNew typed)
            {
                result.Add(typed);
            }
        }
        return result;
    }

    public void Print()
    {
        foreach(T t in _events)
        {
            Console.WriteLine(t);
            Console.WriteLine();
        }
    }
}