using Microsoft.AspNetCore.Mvc;
using StudentApi.DTOs;
using StudentApi.Services;

namespace StudentApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _service;

        public StudentController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _service.GetByIdAsync(id);

            if (student == null)
            {
                return NotFound("Student not found");
            }

            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> Add(StudentDto studentDto)
        {
            var student = await _service.AddAsync(studentDto);

            return Ok(student);
        }
    }
}

//using Microsoft.AspNetCore.Mvc;
//using StudentApi.models;
//namespace StudentApi.Controllers
//{
//    [ApiController]

//    [Route("[controller]")]
//    public class HeelloController : ControllerBase
//    {
//        [HttpGet]
//        public IActionResult Get()
//        {
//            return Ok(
//                "Hello Aswin, My First ASP.NET Core API"
//            );
//        }
//    }

//    [ApiController]
//    [Route("api/[controller]")]
//    public class StudentController : ControllerBase
//    {
//        private static List<Student> students = new List<Student>();

//        [HttpGet]
//        public IActionResult GetStudents()
//        {
//            return Ok(students);
//        }

//        [HttpPost]
//        public IActionResult AddStudent(Student student)
//        {
//            students.Add(student);

//            return Ok(new
//            {
//                message = "Student added successfully",
//                data = student
//            });
//        }
//    }

//}