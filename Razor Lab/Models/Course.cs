namespace MyCourses.Models;

public class Course
{
    // --- Properties ---
    // Primary Key
    public int CourseId { get; set; }
    public int Year { get; set; }
    public string? Title { get; set; }
    public string? Code { get; set; }
    public string? instructor {get; set;}
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    // Collection Navigation (represents the "many" side in one-to-many)
    public List<Assignment>? Assignments { get; set; }
}