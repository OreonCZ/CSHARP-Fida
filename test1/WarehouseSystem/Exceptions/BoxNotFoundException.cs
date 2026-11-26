
public class BoxNotFoundException : Exception
{
    public BoxNotFoundException(string boxCode) : base($"Chyba skladu: Box s kódem '{boxCode}' nebyl ve skladu nalezen!"){}
}