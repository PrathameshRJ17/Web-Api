using APIManytoManysln.Domain;
using Microsoft.EntityFrameworkCore;
using StudentCouAPI.Application;
using StudentCourseAPI.Data;

namespace StuCouAPI.Infrastructure
{
    public class CourseRepository : IStdCou<Course, int>
    {
        private readonly StudentCourseContext _context;

        public CourseRepository(StudentCourseContext context)
        {
            _context = context;
        }

        public async Task<Course> Add(Course entity)
        {
            await _context.Courses.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Course>> gettAll()
        {
            return await _context.Courses.ToListAsync();

        }

        
    }
}
