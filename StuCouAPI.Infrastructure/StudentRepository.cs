using APIManytoManysln.Domain;
using Microsoft.EntityFrameworkCore;
using StudentCouAPI.Application;
using StudentCourseAPI.Data;

namespace StuCouAPI.Infrastructure
{
        public class StudentRepository : IStdCou<Student, int>
        {
            private readonly StudentCourseContext _context;

            public StudentRepository(StudentCourseContext context)
            {
                _context = context;
            }

        public async Task<Student> Add(Student entity)
        {
            await _context.Students.AddAsync(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task<IEnumerable<Student>> gettAll()
            {
                return await _context.Students.ToListAsync();

            }

        //Task<IEnumerable<Student>> IStdCou<Student, int>.gettAll()
        //{
        //    throw new NotImplementedException();
        //}
    }
}
