public class OnlineEvent : Event
{
    public string URL { get; set; }

    public OnlineEvent(string id, string name, string dateTimeText, int? duration, string url) 
    : base(id, name, dateTimeText, duration)
    {
        URL = url;
    }

    public override string ToString()
    {

        string parent = base.ToString();
        return parent + $"\nURL: {URL}";
    }
}