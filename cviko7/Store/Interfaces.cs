// diky interaceum muzeme naimplementovat celou logiku bez toho aniz by produkt nejaky existoval
public interface IFilter
{
    bool IsMatch(IProduct item);
}

public interface IProduct
{
    string Name {get;}
    double Price {get;}
}

public interface IPhysicalProduct : IProduct
{
    double Height {get;}
    double Length {get;}
    double Width {get;}
}

public interface IWheeledVehicle
{
    int WheelCount { get; set; }
}