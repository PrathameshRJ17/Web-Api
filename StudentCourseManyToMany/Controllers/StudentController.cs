using APIManytoManysln.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StuCouAPI.Infrastructure;
using StudentCouAPI.Application.DTO;

namespace StudentCourseManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentService _serve;
        public StudentController(StudentService serve)
        {
            _serve = serve;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _serve.GetAllCourses();
            return Ok(students);
        }

        [HttpPost]
        public async Task<IActionResult> PostStudents([FromBody] createStudentDTO StuDTO)
        {
            var Student = new Student
            {
                StudName = StuDTO.StudName,
                StudEmail = StuDTO.StudEmail
            };
            var createdStudent=await _serve.AddStudents(Student);
            return Ok();

        }


    }
}
