public class Person
{
    // Protected field - demonstrates encapsulation
    protected string name;

    public Person(string name)
    {
        this.name = name;
    }

    public virtual string GetInfo()
    {
        return $"Name: {name}";
    }

    public string Name
    {
        get { return name; }
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                name = value;
            }
        }
    }
}
