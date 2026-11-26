public interface IAnimalEnclosure
{
    string Name {get;}

    void MakeAnimalsSound();

    List<T> GetAnimals<T>();
}