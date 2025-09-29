using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIManytoManysln.Domain
{
    public class Student
    {
        public int StudId { get; set; }
        public string StudName { get; set; }
        public string? StudEmail { get; set; }
        public ICollection<StudentCourse>? StudentCourses { get; set; }


    }
}
