namespace Cviko2;
using System.Globalization;

// proc ascii
class Program
{
    static void Main(string[] args){
        int x = int.Parse("4532");
        Console.WriteLine(x);
        // nebo TryParse

        //Nullable<int> x = new Nullable<int>(80);

        /*
        int? x = null;
        double? xx = null;
        bool? z = null;
        string zz = null;
        
        
        //if (x.HasValue){
        if(x != null){
            //Console.WriteLine(x.Value);
            Console.WriteLine(x);
        }
        else
        {
            Console.WriteLine("null");
        }
        */

        /*

        string? txt = Console.ReadLine();
        int test = ParseInt(txt);
        Console.WriteLine(test);

        int? test2 = ParseIntOrNull(txt);
        if (test2.HasValue){
            int y = test2.Value;
            Console.WriteLine(y);   
        }
        else Console.WriteLine("Chybny vstup");
        */

        /*
        string? txt = Console.ReadLine();
        // rozdil mezi ref a out je ten ze out nemusi mit puvodni hodnotu jako 20. zaroven uz musim u ref uvazovat co tam posilam za hodnotu
        int num = 20;
        if (TryParseInt(txt, ref num)){
            int y = num;
            Console.WriteLine(y);
        }
        else Console.WriteLine("Chybny vstup");
        */

        Colors color = Colors.Red | Colors.Blue;
        Console.WriteLine((int)color);
        //if((color & Colors.Red) != 0){
        if(color.HasFlag(Colors.Red)){
            Console.WriteLine("Cervena");
        }
        else Console.WriteLine("Jina");

    }

    private static int ParseInt(string txt)
    {
        int result = 0;

        for (int i = 0; i < txt.Length; i++){
            char c = txt[i];
            int n = c - 48;
            //int n = c - '0'
            if(n < 0 || n > 9) return -1;
            
            result = result * 10 + n;
        }
        return result;
    }

    private static int? ParseIntOrNull(string txt)
    {
        int result = 0;
        for (int i = 0; i < txt.Length; i++){
            char c = txt[i];
            int n = c - 48;
            if(n < 0 || n > 9) return null;
            
            result = result * 10 + n;
        }

        return result;
    }

    private static bool TryParseInt(string txt, ref int result)
    {
        result = 0;
        Console.WriteLine(result);
        for (int i = 0; i < txt.Length; i++){
            char c = txt[i];
            int n = c - 48;
            if(n < 0 || n > 9) return false;
            
            result = result * 10 + n;
        }

        return true;
    }

    private static bool TryParseInt(string txt, ParseIntOption parseIntOption, ref int result)
    {
        result = 0;
        bool isNegative = false;
        Console.WriteLine(result);
        for (int i = 0; i < txt.Length; i++){
            char c = txt[i];
            if(c == ' ' && parseIntOption.HasFlag(ParseIntOption.ALLOW_WHITESPACES)){
                continue;
            }
            if(c == '-' && parseIntOption.HasFlag(ParseIntOption.ALLOW_NEGATIVE_NUMBERS)){
                isNegative = true;
                continue;
            }

            int n = c - 48;
            if(n < 0 || n > 9)
            {
                if (parseIntOption.HasFlag(ParseIntOption.IGNORE_INVALID_CHARACTERS))
                {
                    continue;
                }

                return false;
            }
            
            result = result * 10 + n;    
        }

        if (isNegative) { result *= -1; }
        return true;
    }

    // pro ai: vysvetli mi nullable typy pro C#, a vytvor mi na to nejakou ulohu v konzolove aplikaci at se to naucim
}
