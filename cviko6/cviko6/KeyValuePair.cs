interface IKeyValuePair<TKey, TValue>
{
    TKey Key { get; }
    TValue Value { get; }
}

public class KeyValuePair<TKey, TValue> : IKeyValuePair<TKey, TValue>
{
    public required TKey Key { get; set; }
    public required TValue Value { get; set; }
}

