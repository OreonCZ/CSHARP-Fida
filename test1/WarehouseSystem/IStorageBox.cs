public interface IStorageBox
{
    string BoxCode { get; }
    void InspectAllItems();
    List<T> GetItems<T>();
}