namespace cviko10;

class MujSort : IComparer<int>
{
    public int Compare(int x, int y)
    {
        // x < y => -79
        // x > y => +48
        // x == y => 0

        /*
        string xStr = x.ToString();
        string yStr = y.ToString();

        if(xStr.Length % 2 == 0)
        {
            if(xStr.Length > yStr.Length){}
        }
        else if(yStr.Length % 2 == 1)
        {
            if(yStr.Length > xStr.Length){}
        }

        return yStr.Length - xStr.Length;
        */

        //return x - y; // od nejmensiho po nejvetsi
        //return y - x; // od nejvetsiho po nejmensi
        //throw new NotImplementedException();

        if(x == y ) { return 0; }

        // obe jsou sude
        if(x % 2 == 0 && y % 2 == 0)
        {
            return x < y ? -1 : 1;
        }

        // obe jsou liche
        if(Math.Abs(x) % 2 == 1 && Math.Abs(y) % 2 == 1)
        {
            return x < y ? -1 : 1;
        }

        if(x % 2 == 0 && Math.Abs(y) % 2 == 1)
        {
            return -1;
        }
        return 1;

    }
}

class MujCarSort : IComparer<Car>
{
    public int Compare(Car? car1, Car? car2)
    {
        return car1.Size - car2.Size;
    }
}

class Car
{
    public int Size { get; set; }
}

class Program
{
    static void Main(string[] args)
    {

        Car[] cars = [
            new Car() { Size = 10 },
            new Car() { Size = 5 },
            new Car() { Size = 1 },
            new Car() { Size = 3 }
        ];
        Array.Sort(cars, new MujCarSort());

        /*
        Console.WriteLine("Hello, World!");
        NumberList list = new NumberList();
        for(int i = 0; i < 10; i++)
        {
            list.Add(i);
        }

        foreach(int i in list.Multiply(10))
        {
            Console.WriteLine(i);
        }

        // to funguje ted jen diky te metode GetIEnumerator
        foreach(int x in list)
        {
            Console.WriteLine(x);
        }
        

        //naucit kdyz dispose tak using (btw takto funguje foreach)
        using(IEnumerator<int> enu = list.GetEnumerator())
        {
            while (enu.MoveNext())
            {
                Console.WriteLine(enu.Current);
            }
            enu.Reset();
            while (enu.MoveNext())
            {
                Console.WriteLine(enu.Current);
            }
        }
    */

        int[] arr = [78, 23, 9, 689, -587, 2];
        List<int> list = [78, 23, 9, 689, -587, 2];
        Array.Sort(arr);
        list.Sort();

        Console.WriteLine(string.Join(", ", arr));
        Console.WriteLine(string.Join(", ", list));
    }
}
