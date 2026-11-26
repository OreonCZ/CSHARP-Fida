namespace cviko6;


class Box<TData>{
    public TData Data { get; set; }
    public TData GetData(){ return Data; }
}

// interface je vzdy public, takze se tam public psat nemusi
interface IMakeSound
{
    void MakeSound();
    int x { get; }
}

class Dog : IMakeSound
{
    public int x { get; }

    public void MakeSound()
    {
        Console.WriteLine("Haf, haff...");
    }
}
class Car : IMakeSound
{
    public int x { get; }

    public void MakeSound()
    {
        Console.WriteLine("Vrum vrum");
    }
}

class Program
{
    static void Main(string[] args)
    {
        /*
        Box<string> box = new Box<string>();
        box.Data = "Auto";
        box.GetData();

        Box<int> box2 = new Box<int>();
        */
        int[] arr1 = [1, 2, 3, 4, 5];
        string[] arr2 = ["A", "B", "C", "D"];

        //ArrayHelper<int>.Swap(arr1, 1, 2);
        ArrayHelper.Swap<int>(arr1, 1, 2);
        //ArrayHelper<string>.Swap(arr2, 1, 2);
        ArrayHelper.Swap<string>(arr2, 1, 2);

        Console.WriteLine(string.Join(", ", arr1));
        Console.WriteLine(string.Join(", ", arr2));

        //arr1 = ArrayHelper<int>.Concat(arr1, arr1);
        arr1 = ArrayHelper.Concat<int>(arr1, arr1);
        //arr2 = ArrayHelper<string>.Concat(arr2, arr2);
        arr2 = ArrayHelper.Concat<string>(arr2, arr2);

        LinearDictionary<string, ValueType> data = new LinearDictionary<string, ValueType>();
        data["A"] = 56;
        data["B"] = 23.55;
        data["B"] = 2;
        data["C"] = true;
        data["D"] = -1;
        // auto tam nejde, tak se to musi omezit
        //data["AA"] = new Car();
        Console.WriteLine(string.Join(", ", data.ToList<int>()));

        IMakeSound[] arr = [new Dog(), new Car()];
        foreach(IMakeSound tmp in arr){ tmp.MakeSound(); }
    }
}
