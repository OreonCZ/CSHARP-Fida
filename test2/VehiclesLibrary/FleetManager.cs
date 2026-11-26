
using Microsoft.VisualBasic;
using VehiclesLibrary;

public class FleetManager
{
    private List<Vehicle> _vehicles = new List<Vehicle>();

    public void AddVehicle(Vehicle vehicle)
    {
        _vehicles.Add(vehicle);
    }

    public Vehicle this[string spz]
    {
        get
        {
            foreach (Vehicle vehicle in _vehicles)
            {
                if (vehicle.SPZ.CompareTo(spz) == 0)
                {
                    return vehicle;
                }
            }
            throw new VehicleNotFoundException(spz);
        }
        set
        {
            for (int i = 0; i < _vehicles.Count; i++)
            {
                if (_vehicles[i].SPZ.CompareTo(spz) == 0)
                {
                    _vehicles[i] = value;
                    return; // Nalezeno a přepsáno -> ukončíme setter
                }
            }
            AddVehicle(value);
        }
    }
}