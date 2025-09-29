using APIManytoManysln.Domain;
using StudentCouAPI.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StuCouAPI.Infrastructure
{
    public class StudentService
    {
        private readonly IStdCou<Student, int> _usrrepo;

        public StudentService(IStdCou<Student, int> usrrepo)
        {
            _usrrepo = usrrepo;
        }

        public async Task<IEnumerable<Student>> GetAllCourses()
        {
            return await _usrrepo.gettAll();
        }

        public async Task<Student> AddStudents(Student entity)
        {
            return await _usrrepo.Add(entity);
        }

        
    }
}
