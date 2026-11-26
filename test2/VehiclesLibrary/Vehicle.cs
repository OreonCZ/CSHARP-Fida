namespace VehiclesLibrary;

public class Vehicle
{
    public string SPZ { get; }
    public string Brand { get; set; }
    public DateTime LastServiceDate { get; set; }
    public bool IsServiceOverdue
    {
        get
        {
            TimeSpan timeSpan = new DateTime(2026, 11, 15) - LastServiceDate;
            return timeSpan.TotalDays > 365;  
        }
    }

    public int Mileage { get; set; }

    public Vehicle(string spz, string brand, DateTime dateTime, int mileage)
    {
        SPZ = spz;
        Brand = brand;
        LastServiceDate = dateTime;
        Mileage = mileage;
    }

    public override string ToString()
    {
        return $"{SPZ} - {Brand} ({Mileage} km, poslední servis: {LastServiceDate:dd.MM.yyyy})";
    }
}
