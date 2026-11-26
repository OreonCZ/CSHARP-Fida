
using Store;

public class DuplicateProductException : Exception
{
    //nebo
    //public IProduct Product{get;}
    public DuplicateProductException(IProduct product) : base("Duplicitni produkt")
    {
        //Product = product;
    }
}