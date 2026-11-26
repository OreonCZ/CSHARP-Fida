public class Warehouse
{
    private List<IStorageBox> _storageBoxes = new List<IStorageBox>();

    public void AddBox(IStorageBox storageBox)
    {
        _storageBoxes.Add(storageBox);
    }

    public IStorageBox this[string boxCode]
    {
        get
        {
            foreach(IStorageBox box in _storageBoxes)
            {
                if(box.BoxCode.CompareTo(boxCode) == 0)
                {
                    return box;
                }
            }
            throw new BoxNotFoundException(boxCode);
        }
        set
        {
            // Při warehouse["BOX-101"] = novýBox zkontrolujeme, zda už box existuje
            for (int i = 0; i < _storageBoxes.Count; i++)
            {
                if (_storageBoxes[i].BoxCode.CompareTo(boxCode) == 0)
                {
                    // Přepíšeme stávající box novou hodnotou ze slova `value`
                    _storageBoxes[i] = value;
                    return;
                }
            }

            // Pokud box neexistoval, přidáme nový box předaný ve `value`
            _storageBoxes.Add(value);
        }
    }
}