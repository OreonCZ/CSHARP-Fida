public class VehicleNotFoundException : Exception
{
    public VehicleNotFoundException(string spz) : 
    base($"Vozidlo s SPZ '{spz}' nebylo v evidenci nalezeno!"){}
}