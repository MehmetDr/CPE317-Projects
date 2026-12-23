namespace StudentRegister;

/// <summary>
/// Delegate for handling mark addition notifications.
/// </summary>
/// <param name="msg">The notification message describing the added mark.</param>
public delegate void MarkHandler(string msg);

/// <summary>
/// Represents a student with a validated mark and course information.
/// </summary>
public class Student : Person
{
    private int mark;

    /// <summary>
    /// Occurs once each time a valid mark (0–100) is assigned to the student.
    /// </summary>
    public event MarkHandler? OnMarkAdded;

    /// <summary>
    /// Gets the course in which the student is enrolled.
    /// </summary>
    public CourseCode Course { get; }

    /// <summary>
    /// Gets or sets the student's mark. Valid values are between 0 and 100 inclusive.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the value is outside 0–100.</exception>
    public int Mark
    {
        get => mark;
        set
        {
            if (value < 0 || value > 100)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Mark must be between 0 and 100.");
            }

            mark = value;
            OnMarkAdded?.Invoke($"[Event] {name} received mark {mark} in {Course.Code}.");
        }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Student"/> class.
    /// </summary>
    /// <param name="name">The student's name.</param>
    /// <param name="id">The student's identifier.</param>
    /// <param name="course">The course code associated with the student.</param>
    public Student(string name, int id, CourseCode course) : base(name, id)
    {
        Course = course;
    }

    /// <summary>
    /// Prints the student's ID, name, course, and current mark to the console.
    /// </summary>
    public override void Describe()
    {
        Console.WriteLine($"Student #{id}: {name} | Course: {Course} | Mark: {Mark}");
    }
}
