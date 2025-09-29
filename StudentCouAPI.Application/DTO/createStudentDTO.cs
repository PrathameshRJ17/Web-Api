using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentCouAPI.Application.DTO
{
    public class createStudentDTO
    {
       
        public string StudName { get; set; }
        public string StudEmail { get; set; }
        public bool IsDeleted { get; set; }

    }
}
