using System.Collections;

public class NumberEnumerator : IEnumerator<int>
{
    private List<int> data = new List<int>();

    public NumberEnumerator(List<int> data)
    {
        this.data = data;
    }

    private int index = -1;

    public int Current
    {
        get { return data[index]; }
    }

    object IEnumerator.Current => Current;

    public void Dispose()
    {
    }

    public bool MoveNext()
    {
        index++;
        while(index < data.Count && data[index] % 2 == 1){ index++; }

        return index < data.Count;
    }

    public void Reset()
    {
        index = -1;
    }

}