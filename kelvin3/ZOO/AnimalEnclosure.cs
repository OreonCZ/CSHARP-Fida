
public abstract class AnimalEnclosure<T> : IAnimalEnclosure
{
    public string Name {get;}
    private List<T> _animals = new List<T>();

    public AnimalEnclosure(string name)
    {
        Name = name;
    }

    public void Add(T animal)
    {
        _animals.Add(animal);
    }

    public List<TInterface> GetAnimals<TInterface>()
    {
        List<TInterface> temp = new List<TInterface>();
        foreach(T animal in _animals)
        {
            if(animal is TInterface target)
            {
                temp.Add(target);
            }
        }
        return temp;
    }

    public virtual void MakeAnimalsSound()
    {
        foreach (T animal in _animals)
        {
            if(animal is ISoundEmitter soundEmitter)
            {
                soundEmitter.MakeSound();
            }
        }
    }

}