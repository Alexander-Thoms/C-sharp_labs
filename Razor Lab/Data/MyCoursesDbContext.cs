using Microsoft.EntityFrameworkCore;
using MyCourses.Models;

namespace MyCourses.Data;

public class MyCoursesDbContext : DbContext
{
    // --- Constructors ---
    public MyCoursesDbContext(DbContextOptions<MyCoursesDbContext> options)
        : base(options) { }

    // --- Properties ---
    // EF Core uses DbSet properties to query and save instances of your entities.
    public virtual DbSet<Course>? Courses { get; set; }
    public virtual DbSet<Assignment>? Assignments { get; set; }

    // --- Methods ---
    // OnModelCreating provides a central location to customize how entities map to database tables.
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // By default, EF Core names tables after the DbSet properties (plural).
        // Here we explicitly configure singular table names.
        modelBuilder.Entity<Course>().ToTable("Course");
        modelBuilder.Entity<Assignment>().ToTable("Assignment");
    }
}