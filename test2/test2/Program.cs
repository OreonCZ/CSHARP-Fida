using VehiclesLibrary;

namespace test2;

class Program
{
    static void Main(string[] args)
    {
        string txt = File.ReadAllText(args[0]);

        FleetManager fleetManager = new FleetManager();
        string[] temp = txt.Replace("\r", "").Split('\n', StringSplitOptions.RemoveEmptyEntries);
        
        int i = 0;
        while(i < temp.Length)
        {
            string[] tempSplit = temp[i].Split(';');
            string spz = tempSplit[0];
            string brand = tempSplit[1];
            
            /*
            string date = tempSplit[2];
            string[] dateNumbers = date.Split('.', StringSplitOptions.RemoveEmptyEntries);
            DateTime dateTime = new DateTime(int.Parse(dateNumbers[2]), 
                int.Parse(dateNumbers[1]), int.Parse(dateNumbers[0]));
            */
            DateTime dateTime = DateTime.Parse(tempSplit[2]);

            int mileage = int.Parse(tempSplit[3]);
            fleetManager.AddVehicle(new Vehicle(spz, brand, dateTime, mileage));
            i++;
        }

        Console.WriteLine("VYHLEDÁNÍ VOZIDLA 1AV1234:");
        Console.WriteLine("----------");
        Vehicle foundVehicle = fleetManager["1AV1234"];
        Console.WriteLine(foundVehicle);

        Console.WriteLine("\nTEST VÝJIMKY:");
        Console.WriteLine("----------");
        try
        {
            Vehicle missingVehicle = fleetManager["9999999"];
        }
        catch (VehicleNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}
