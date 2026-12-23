namespace StudentRegister;

/// <summary>
/// Abstract base class representing a person.
/// </summary>
public abstract class Person
{
    /// <summary>
    /// The person's full name.
    /// </summary>
    protected string name;

    /// <summary>
    /// The person's unique identifier.
    /// </summary>
    protected int id;

    /// <summary>
    /// Initializes a new instance of the <see cref="Person"/> class.
    /// </summary>
    /// <param name="name">The person's name.</param>
    /// <param name="id">The person's identifier.</param>
    protected Person(string name, int id)
    {
        this.name = name;
        this.id = id;
    }

    /// <summary>
    /// Gets the person's name.
    /// </summary>
    public string Name => name;

    /// <summary>
    /// Prints a description of the person to the console.
    /// </summary>
    public abstract void Describe();
}
