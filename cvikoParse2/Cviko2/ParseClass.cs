
namespace Cviko2;
    
public enum ParseIntOption {
    NONE,
    ALLOW_WHITESPACES,
    ALLOW_NEGATIVE_NUMBERS,
    IGNORE_INVALID_CHARACTERS
};

public class ParseClass
{
    public int ParseInt(string? parse)
    {
        if (Int32.TryParse(parse, out int numValue)) return numValue;
        return -1;
    }

    public int? ParseIntOrNull(string? parse)
    {
        if (Int32.TryParse(parse, out int numValue)) return numValue;
        //else if(parse is null) return null;
        return null;
    }

    public bool TryParseInt(string? parse)
    {
        if (Int32.TryParse(parse, out int numValue)) return true;

        return false;
    }

    public bool TryParseInt(string? parse, ParseIntOption parseIntOption, out int result)
    {
        //return int.TryParse(parse, out result);

        if (Int32.TryParse(parse, out result)) return true;
        
        else {
            result = -1;
            return false;
        }
    }
}