public abstract class Event
{
    public string Name { get; set; }
    
    // ===================================

    // bools pro kontrolu jestli je nastaveno. Tazani funguje krizem
    private bool _isStartSet;
    private bool _isEndSet;


    private DateTime _start;
    public DateTime Start { 
        get { return _start; } 
        set {
            _start = value;
            _isStartSet = true;

            if (_isEndSet && _start > _end)
            {
                var temp = _start;
                _start = _end;
                _end = temp;
            }
        } 
    }


    private DateTime _end;
    public DateTime End { 
        get { return _end; } 
        set {
            _end = value;
            _isEndSet = true;

            if(_isStartSet && _end < _start)
            {
                DateTime temp = _start;
                _start = _end;
                _end = temp;
            }
        }}

    // ===================================
    

    // IsUpcoming vraci true pokud je hodnota vlastnosti Start vetsi
    public bool IsUpcoming { 
        get { 
            DateTime fixedCurrentDate = new DateTime(2025, 10, 15, 15, 0, 0);
            return Start > fixedCurrentDate;
        } 
    }

    // ===================================
    // ===================================


    public Event(string name, DateTime start, DateTime end)
    {
        Name = name;
        Start = start;
        End = end;
    }

    public abstract DateTime? GetReminderTime();

    public override string ToString()
    {
        return $"{Name}: {Start} - {End}";
    }
}