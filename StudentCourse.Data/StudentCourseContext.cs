using APIManytoManysln.Domain;
using Microsoft.EntityFrameworkCore;

namespace StudentCourseAPI.Data
{
    public class StudentCourseContext : DbContext
    {
        public StudentCourseContext(DbContextOptions<StudentCourseContext> options) : base(options) { }
        public DbSet<StudentCourse> studentCourses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("data source=DESKTOP-QU6AR53;database=StdCouManyTManyAPI;integrated security=true;trustservercertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {//fluent API
            modelBuilder.Entity<Student>(
                u =>
                {
                    u.HasKey(x => x.StudId);
                    u.Property(x => x.StudName).IsRequired().HasMaxLength(20);
                    u.HasIndex(x => x.StudEmail).IsUnique();
                });

            modelBuilder.Entity<Course>(
                p =>
                {
                    p.HasKey(x => x.CourseId);
                    p.Property(x => x.Name).IsRequired().HasMaxLength(20);
                });

            modelBuilder.Entity<StudentCourse>(
                up =>
                {
                    up.HasKey(x => new { x.StudId, x.CourseId });
                    up.HasOne(x => x.Student)
                    .WithMany(up => up.StudentCourses)
                    .HasForeignKey(x => x.StudId)
                    .OnDelete(DeleteBehavior.Cascade);
                });

            modelBuilder.Entity<StudentCourse>(
                up =>
                {
                    up.HasKey(x => new { x.StudId, x.CourseId });
                    up.HasOne(x => x.Course)
                    .WithMany(up => up.StudentCourses)
                    .HasForeignKey(x => x.CourseId)
                    .OnDelete(DeleteBehavior.Cascade);
                });


        }
    }
}
