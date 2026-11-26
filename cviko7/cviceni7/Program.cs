using Store;
using Store.Products;

namespace cviceni7;

class Program
{
    static void Main(string[] args)
    {
        Stock<IProduct> stock = new Stock<IProduct>();
        /*
        try
        {
            Test();
        }
        catch(DivideByZeroException ex)
        {
            Console.WriteLine("Delis nulou: "+ ex.Message);
            //throw;
        }
        catch(NullReferenceException ex)
        {
            Console.WriteLine("Mas tam null: "+ ex.Message);
            //throw;
        }
        catch(Exception ex)
        {
            Console.WriteLine("Doslo k chybe: "+ ex.Message);
            //throw;
        }
        finally
        {
            Console.WriteLine("Spusti se vzdy");
        }
        */
        Voucher voucher1 = new Voucher(){ Name = "Masaz" };
        stock.Add(voucher1);
        try
        {
            //stock.Add();
            
        } catch(DuplicateProductException ex)
        {
            Console.WriteLine("Produkt " + ex + " nebyl pridan");
        }
        //stock.Add(new Car(){ Width = 100})
        
        FilterEvaluator filterEvaluator = new FilterEvaluator();
        filterEvaluator.Add(new WidthFilter() {MinWidth = 150});
        
        foreach(IProduct product in stock.Filter(filterEvaluator))
        {
            Console.WriteLine(product.Name);
        }

        Console.WriteLine("Aplikace konci");
    }

    private static void Test()
    {
        /*
        int i = 0;
        int r = 10 / 0;
        */

        //throw new Exception("Moje chyba");
        //throw new MyException("Moje chyba"){MyData = 10};
    }
}

class MyException : Exception
{
    public int MyData {get;}
    public MyException(string m) : base(m){}
}
