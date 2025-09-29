using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIManytoManysln.Domain
{
    public class Course
    {
        public int CourseId { get; set; }
        public required string Name { get; set; }
        public required string Description { get; set; }
        public ICollection<StudentCourse>? StudentCourses { get; set; }

    }
}
