using System.Runtime.Serialization.Formatters;
using Store;

public class FilterEvaluator : IFilter
{
    private List<IFilter> filters = new List<IFilter>();
    
    public void Add(IFilter filter)
    {
        filters.Add(filter);
    }

    public bool IsMatch(IProduct product)
    {
        foreach(IFilter filter in filters)
        {
            if (!filter.IsMatch(product))
            {
                return false;
            }
        }
        return true;
    }
}
