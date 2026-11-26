namespace WarehouseSystem.Models;

public struct Dimensions
{
    public int Length { get; set; }
    public int Width { get; set; }
    public int Height { get; set; }

    public Dimensions(int length, int width, int height)
    {
        Length = length;
        Width = width;
        Height = height;
    }

    public int CalculateVolume()
    {
        return Length * Width * Height;
    }

    public static Dimensions? Parse(string input)
    {
        if(string.IsNullOrEmpty(input)) return null;

        string[] temp = input.Replace("\r", "").Split('x');

        if(temp.Length != 3) return null;

        if(int.TryParse(temp[0], out int tempLength) 
        && int.TryParse(temp[1], out int tempWidth) 
        && int.TryParse(temp[2], out int tempHeight))
        {
            return new Dimensions { Length = tempLength, Width = tempWidth, Height = tempHeight };
        }

        return null;

        /*
        if (string.IsNullOrEmpty(input)) return null;

        string[] temp = input.Replace("\r", "").Split('x');

        if (temp.Length != 3) return null;

        bool isLengthOk = int.TryParse(temp[0], out int length);
        bool isWidthOk = int.TryParse(temp[1], out int width);
        bool isHeightOk = int.TryParse(temp[2], out int height);

        // Pokud jakýkoliv převod selhal, vrátíme null
        if (!isLengthOk || !isWidthOk || !isHeightOk)
        {
            return null;
        }

        return new Dimensions(length, width, height);
        
        */
    }

}
