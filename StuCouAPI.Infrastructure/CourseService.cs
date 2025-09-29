using APIManytoManysln.Domain;
using StudentCouAPI.Application;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StuCouAPI.Infrastructure
{
    public class CourseService
    {
        private readonly IStdCou<Course, int> _usrrepo;

        public CourseService(IStdCou<Course, int> usrrepo)
        {
            _usrrepo = usrrepo;
        }

        public async Task<IEnumerable<Course>> GetAllCourses()
        {
            return await _usrrepo.gettAll();
        }

        public async Task<Course> AddCourses(Course entity)
        {
            return await _usrrepo.Add(entity);
        }
    }
}
