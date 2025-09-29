using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIManytoManysln.Domain
{
    public class StudentCourse
    {
        public int StudId { get; set; }
        public Student Student { get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public bool IsDeleted { get; set; }
    }
}
