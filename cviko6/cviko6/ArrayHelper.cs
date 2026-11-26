/*
public class ArrayHelper<TData>{
    
    public static void Swap(TData[] array, int index1, int index2)
    {
        TData temp = array[index1];
        array[index1] = array[index2];
        array[index2] = temp;
    }

    public static TData[] Concat(TData[] arr1, TData[] arr2)
    {
        TData[] newArray = new TData[arr1.Length + arr2.Length];
        arr1.CopyTo(newArray, 0);
        arr1.CopyTo(newArray, arr1.Length);
        return newArray;
    }
}
*/
// podle uziti se zozhodujeme zda chceme celou tridu generickou nebo jen prvky uvnitr

public class ArrayHelper{
    
    public static void Swap<TData>(TData[] array, int index1, int index2)
    {
        TData temp = array[index1];
        array[index1] = array[index2];
        array[index2] = temp;
    }

    public static TData[] Concat<TData>(TData[] arr1, TData[] arr2)
    {
        TData[] newArray = new TData[arr1.Length + arr2.Length];
        arr1.CopyTo(newArray, 0);
        arr1.CopyTo(newArray, arr1.Length);
        return newArray;
    }
}