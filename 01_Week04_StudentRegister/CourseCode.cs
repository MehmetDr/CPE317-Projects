namespace StudentRegister;

/// <summary>
/// Represents a university course code and its credit value.
/// </summary>
public struct CourseCode
{
    /// <summary>
    /// Gets the course code (for example, "CPE 317").
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the number of credits for the course.
    /// </summary>
    public int Credits { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="CourseCode"/> struct.
    /// </summary>
    /// <param name="code">The course code text.</param>
    /// <param name="credits">The credit count for the course.</param>
    public CourseCode(string code, int credits)
    {
        Code = code;
        Credits = credits;
    }

    /// <summary>
    /// Returns a formatted string representing the course code and credits.
    /// </summary>
    /// <returns>The course code followed by its credits in parentheses.</returns>
    public override string ToString() => $"{Code} ({Credits} credits)";
}
