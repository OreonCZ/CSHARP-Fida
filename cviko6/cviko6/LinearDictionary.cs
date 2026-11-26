
// chinese, ten Interface IComparable pouziva int a bool napr
public class LinearDictionary<TKey, TValue> where TKey : IComparable
{
    List<IKeyValuePair<TKey, TValue>> data = new List<IKeyValuePair<TKey, TValue>>();

    // indexer ... NAUCIT
    public TValue this[TKey key]
    {
        get
        {
            foreach(IKeyValuePair<TKey, TValue> tmp in data)
            {
                // nefunguje
                //if(tmp.Key == key){ return tmp.Value; }
                
                // funguje
                //if(tmp.Key.Equals(key)){ return tmp.Value; }

                if(tmp.Key.CompareTo(key) == 0){ return tmp.Value; }
            }

            // podle Value vrati typ ktery ma
            return default;
        }
        set
        {
            foreach(IKeyValuePair<TKey, TValue> tmp in data)
            {
                if(tmp.Key.CompareTo(key) == 0)
                {
                    data.Remove(tmp);
                    break;
                }
            }

            data.Add(new KeyValuePair<TKey, TValue>() { Key = key, Value = value});
        }
    }

    public List<T> ToList<T>() where T : TValue
    {
        List<T> result = new List<T>();

        foreach(IKeyValuePair<TKey, TValue> tmp in data)
        {
            // timto zkontroluju jestli to je typ T
            if(tmp.Value is T x)
            {
                result.Add(x);
            }
        }
        return result;
    }
}