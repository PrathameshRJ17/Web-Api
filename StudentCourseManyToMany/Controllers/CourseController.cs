using APIManytoManysln.Domain;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StuCouAPI.Infrastructure;
using StudentCouAPI.Application.DTO;

namespace StudentCourseManyToMany.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly CourseService _serve;
        public CourseController(CourseService serve)
        {
            _serve = serve;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var Courses = await _serve.GetAllCourses();
            return Ok(Courses);
        }

        [HttpPost]
        public async Task<IActionResult> PostCourses([FromBody] createCourseDTO couDTO)
        {
            var Course = new Course
            {
                Name = couDTO.Name,
                Description = couDTO.Description
            };
            var createdStudent = await _serve.AddCourses(Course);
            return Ok();

        }
    }
}
