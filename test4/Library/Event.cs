
using System.Text;

public abstract class Event
{
    private string _name = null!;
    public string Name { 
        get {
            return _name;
        }
        set
        {
            if(string.IsNullOrEmpty(value))
                throw new ArgumentException("Nazev udalosti je povinny");
            
            _name = value;
        }
    }
    public string Id { get; }

    private string _dateTimeText = null!;
    public string DateTimeText
    {
        get
        {
            return _dateTimeText;
        }
        set
        {
            string[] parts = value.Split('T');
            if(parts.Length != 2)
            {
                throw new FormatException("Datum a cas musi byt ve formatu 'datumTcas'.");
            }
            _dateTimeText = value;
            Date = parts[0];
            Time = parts[1];
        }
    }
    
    public string Date { get; private set; } = null!;
    public string Time { get; private set; } = null!;

    public int? Duration { get; set; }

    public Event(string id, string name, string dateTimeText, int? duration){
        Id = id;
        Name = name;
        DateTimeText = dateTimeText;
        Duration = duration;
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine($"ID: {Id}");
        sb.AppendLine($"Nazev: {Name}");
        sb.AppendLine($"Datum: {Date}");
        sb.AppendLine($"Cas: {Time}");
        sb.Append($"Delka: {(Duration.HasValue ? Duration.ToString() : "neznama")}");
        return "";
    }
}