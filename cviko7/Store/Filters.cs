
public class WidthFilter : IFilter
{
    public double? MinWidth {get; set;}
    public double? MaxWidth {get; set;}
    public bool IsMatch(IProduct product)
    {
        if(MinWidth == null && MaxWidth == null)
        {
            throw new Exception("MinWidth a MaxWidth nesmi byt soucasne null");
        }

        if(product is IPhysicalProduct x)
        {
            if(x.Width < MinWidth || x.Width > MaxWidth)
            {
                return false;
            }
            return true;
        }
        return false;
    }
}

class PriceFilter
{
    
}