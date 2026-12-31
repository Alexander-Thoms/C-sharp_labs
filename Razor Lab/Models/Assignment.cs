namespace MyCourses.Models;

public class Assignment
{
    // --- Properties ---
    // Primary Key
    public int AssignmentId { get; set; }
    // Foreign Key
    public int CourseId { get; set; }
    public string? Title { get; set; }
    // Reference Navigation (represents the "one" side in one-to-many)
    public Course? Course { get; set; }
    public DateTime Start { get; set; }
    public DateTime Due { get; set; }
}
