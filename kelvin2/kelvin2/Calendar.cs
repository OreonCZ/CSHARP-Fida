public class Calendar
{
    private readonly List<Event> _events = new List<Event>();
    
    public void Add(Event ev)
    {
        _events.Add(ev);
    }

    // indexer se 3 parametry (rok, mesic, den)
    // indexer umoznuje priustupovat k instanci tridy pomoci [] ... misto toho abych psal napr calendar.Metoda(neco neco)
    public Event[] this[int year, int month, int day]
    {
        get {
            DateTime targetDate = new DateTime(year, month, day).Date;

            return _events
                .Where(e => e.Start.Date <= targetDate && e.End.Date >= targetDate)
                .ToArray();
        }
    }

    // vraci vsechny upcoming eventy, kde dany event je IsUpcoming == true, a prevede vysledek do array ktery se vraci
    public Event[] GetAllUpcoming()
    {
        return _events.Where(e => e.IsUpcoming).ToArray();
    }

}