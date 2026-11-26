using System.Collections;

//yield to cele zjednodusi (nemusime delat return new NumberEnumerator(data), dela za nas napr
// to MoveNext a celou logiku)
//on za nas tu tridu vygeneruje NumberEnumerator

public class NumberList : IEnumerable<int>
{
    private List<int> data = new List<int>();

    public void Add(int value)
    {
        data.Add(value);
    }

    public IEnumerable<int> Multiply(int n)
    {
        foreach(int i in data)
        {
            yield return i * n;
        }
    }

    public IEnumerator<int> GetEnumerator()
    {
 
        /* toto pak odkomentarovat
        foreach(int n in data)
        {
            if(n % 2 == 0)
            {
                Console.WriteLine("Pred yield");
                yield return n;
                Console.WriteLine("Po yield");
                yield return 100;
            }
        }
        */
        //ukol
        for(int i = 0; i < data.Count; i++)
        {
            int idx = data.Count - i - 1;
            yield return data[i];
            if(i >= idx) { break; }
            yield return data[idx];
        }

        //return new NumberEnumerator(data);
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

}