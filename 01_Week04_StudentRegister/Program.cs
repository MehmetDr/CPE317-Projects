namespace StudentRegister;

/// <summary>
/// Entry point for the Student Register console application.
/// </summary>
public class Program
{
    /// <summary>
    /// Creates students, subscribes to mark events, assigns marks, and displays summaries.
    /// </summary>
    /// <param name="args">Command-line arguments.</param>
    public static void Main(string[] args)
    {
        CourseCode course = new CourseCode("CPE 317", 4);

        Student student1 = new Student("Alice", 101, course);
        Student student2 = new Student("Bob", 102, course);

        student1.OnMarkAdded += msg => Console.WriteLine(msg);
        student2.OnMarkAdded += msg => Console.WriteLine(msg);

        student1.Mark = 85;
        student2.Mark = 92;

        try
        {
            student1.Mark = 120;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"[Rejected] {ex.Message}");
        }

        student1.Describe();
        student2.Describe();
    }
}
