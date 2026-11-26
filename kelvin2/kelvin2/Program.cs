
using System.Globalization;

namespace kelvin2;

enum EventTypes
{
    APPOINTMENT,
    MEETING,
    HOLIDAY,
}

class Program
{
    static Calendar ParseFileToCalendar(string[] lines)
    {
        Calendar calendar = new Calendar();
        CultureInfo culture = CultureInfo.GetCultureInfo("cs-CZ");

        int i = 0;
        // bezi dokud i nedosahne indexu posledniho radku v souboru
        while(i < lines.Length)
        {
            // z konkretniho radku i orizne z obou koncu jakekoliv mezery... string header se v podminkach testuje
            string header = lines[i].Trim();
            if (string.IsNullOrEmpty(header))
            {
                i++;
                continue;
            }

        #region ++i++
        /*
            int a = 5;
            int aPre = ++a;
            // a = 6, aPre = 6

            int b = 5;
            int bPost = b++;
            // b = 6, bPost = 5
        */
        #endregion
            
            // fancy
            if(header == $"{nameof(EventTypes.APPOINTMENT)}:")
            {
                string name = lines[++i];
                string[] dates = lines[++i].Split(';');
                DateTime start = DateTime.Parse(dates[0].Trim(), culture);
                DateTime end = DateTime.Parse(dates[1].Trim(), culture);

                calendar.Add(new Appointment(name, start, end));
                i++;
            }

            else if (header == $"{nameof(EventTypes.MEETING)}:")
            {
                // nejprve se presune o 1 dal a pak text tohoto radku ulozi do name
                string name = lines[++i];
                //opet se presune, a metoda Split to rozdeli podle ';' na dvoudilne pole stringu (0 zacatek, 1 konec)
                string[] dates = lines[++i].Split(';');
                DateTime start = DateTime.Parse(dates[0].Trim(), culture);
                DateTime end = DateTime.Parse(dates[1].Trim(), culture);

                Attendee[] attendees = Attendee.ParseAttendees(lines[++i]);

                calendar.Add(new Meeting(name, start, end, attendees));
                i++;
            }
            else if (header == $"{nameof(EventTypes.HOLIDAY)}:")
            {
                string name = lines[++i];
                string[] dates = lines[++i].Split(';');
                DateTime start = DateTime.Parse(dates[0].Trim(), culture);
                DateTime end = DateTime.Parse(dates[1].Trim(), culture);

                string location = lines[++i];
                Attendee[] attendees = Attendee.ParseAttendees(lines[++i]);

                calendar.Add(new Holiday(name, start, end, location, attendees));
                i++;
            }

            else i++;

        }
        return calendar;
    }
        // ================================================\
        // |/\|\/|/\|\/|/\|\/|/\|\/|/\|\/|/\|\/|/\|\/|/\|\/|
        // ================================================/


    static void Main(string[] args)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("cs-CZ");
        
        string txt = File.ReadAllText(args[0]);
        // kvuli windows znaku "\r" to musime zmenit na whitespace pro kompatibilitu
        string[] lines = txt.Replace("\r", "").Split('\n');


        // takto to jde taky, misto new Calendar()... ze metoda ParseFileToCalendar je typ Calendar AAAAAAA
        Calendar calendar = ParseFileToCalendar(lines);

        int year = 2025;
        int month = 10;
        int day = 15;
        Event[] todayEvents = calendar[year, month, day];
        
        // ===================================
        
        Console.WriteLine("DNEŠNÍ UDÁLOSTI:");
        Console.WriteLine("----------");

        foreach(Event ev in todayEvents)
        {
            Console.WriteLine(ev);
        }
        Console.WriteLine();

        // ===================================

        Console.WriteLine("LIDÉ SE KTERÝMI SE DNES UVIDÍM:");
        Console.WriteLine("----------");
        foreach(Event ev in todayEvents)
        {
            // zjisteni zda udalost implementuje interface IAttendees
            if(ev is IAttendees attendeesEv)
            {
                foreach(Attendee attendee in attendeesEv.Attendees)
                {
                    Console.WriteLine($"{attendee.Name} - {ev.Start}");
                }
            }
        }
        Console.WriteLine();

        // ===================================

        Console.WriteLine("ČASY PŘIPOMENUTÍ DNEŠNÍCH UDÁLOSTÍ:");
        Console.WriteLine("----------");
        foreach (Event ev in todayEvents)
        {
            DateTime? reminder = ev.GetReminderTime();
            Console.WriteLine($"{ev} => {reminder}");
        }
        Console.WriteLine();

        // ===================================

        Console.WriteLine("BUDOUCÍ UDÁLOSTI:");
        Console.WriteLine("----------");
        foreach(Event ev in calendar.GetAllUpcoming())
        {
            Console.WriteLine(ev);
        }


    }
}
