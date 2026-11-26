
using Store;

public class InvalidFilterArgumentsException : Exception
{
    //nebo
    //public IProduct Product{get;}
    public InvalidFilterArgumentsException(string msg) : base(msg)
    {
        //Product = product;
    }
}