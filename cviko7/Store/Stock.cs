namespace Store;

public class Stock<T> where T : IProduct 
{
    private List<T> products = new List<T>();

    public void Add(T item)
    {
        foreach(T tmp in products)
        {
            if(Object.ReferenceEquals(item, tmp))
            {
                throw new DuplicateProductException(item);

            }
        }
        
        products.Add(item);   
    }

    public List<T> Filter(FilterEvaluator filterEvaluator)
    {
        List<T> result = new List<T>();
        foreach(T tmp in result)
        {
            if (filterEvaluator.IsMatch(tmp))
            {
                result.Add(tmp);
            }
        }

        return result;
    }
}
