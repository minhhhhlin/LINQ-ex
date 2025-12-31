using DemoWebAPI_2.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DemoWebAPI_2.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _studentService.GetAllStudents();
            return Ok(students);
        }

        [HttpGet("/age{age}")]
        public async Task<IActionResult> GetStudentByAge(int age)
        {
            var students = await _studentService.GetStudentByAge(age);
            return Ok(students);
        }

        [HttpGet("/gpa{gpa}")]
        public async Task<IActionResult> GetStudentByGPA(double gpa)
        {
            var students = await _studentService.GetStudentByGPA(gpa);
            return Ok(students);
        }

        [HttpGet("/name{name}")]
        public async Task<IActionResult> GetStudentByName(string name)
        {
            var students = await _studentService.GetStudentByName(name);
            return Ok(students);
        }

        [HttpGet("/count")]
        public async Task<IActionResult> CountStudent()
        {
            var total = await _studentService.CountStudent();
            return Ok(total);
        }

        [HttpGet("/age-gpa")]
        public async Task<IActionResult> GetStudentsByAgeAndGPA()
        {
            var students = await _studentService.GetStudentsByAgeAndGPA();
            return Ok(students);
        }

        [HttpGet("/desc")]
        public async Task<IActionResult> GetStudentOrderByDescending()
        {
            var students = await _studentService.GetStudentOrderByDescending();
            return Ok(students);
        }

        [HttpGet("/top3")]
        public async Task<IActionResult> GetTop3Students()
        {
            var students = await _studentService.GetTop3Students();
            return Ok(students);
        }

        [HttpGet("/class")]
        public async Task<IActionResult> GetStudentsByClassId()
        {
            var students = await _studentService.GetStudentsByClassId();
            return Ok(students);
        }

        [HttpGet("/check-gpa")]
        public async Task<IActionResult> CheckStudentGPA()
        {
            var exists = await _studentService.CheckStudentGPA();
            return Ok(exists);
        }

        [HttpGet("/full-name{fullName}")]
        public async Task<IActionResult> GetStudentByFullName(string fullName)
        {
            var student = await _studentService.GetStudentByFullName(fullName);
            return Ok(student);
        }

        [HttpGet("/name-classname")]
        public async Task<IActionResult> GetStudentsByNameOrClassName(string name, string classname)
        {
            var students = await _studentService.GetStudentsByNameOrClassName(name, classname);
            return Ok(students);
        }

        [HttpGet("/pagination")]
        public async Task<IActionResult> GetStudentsWithPagination(int page, int pagesize)
        {
            var students = await _studentService.GetStudentsWithPagination(page, pagesize);
            return Ok(students);
        }

        [HttpGet("/search-filter-pagination")]
        public async Task<IActionResult> GetStudent(string name, double gpa, int page, int pagesize)
        {
            var students = await _studentService.GetStudent(name, gpa, page, pagesize);
            return Ok(students);
        }

        [HttpPost]
        public async Task<IActionResult> AddStudent([FromBody] DTO.StudentCreateDto dto)
        {
            await _studentService.AddStedent(dto);
            return Ok();
        }

        [HttpPut("id")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] DTO.StudentCreateDto dto)
        {
            await _studentService.UpdateStudent(id, dto);
            return Ok();
        }

        [HttpGet("top-student-in-class")]
        public async Task<IActionResult> GetTopStudentInClass(int id)
        {
            var student = await _studentService.GetTop1GpaInClass(id);
            return Ok(student);
        }

        [HttpGet("gpa-higher")]
        public async Task<IActionResult> GetStudentGpaHigherThanClassAverage()
        {
            var student = await _studentService.GetStudentGpaHigherThanClassAverage();
            return Ok(student);
        }

        [HttpGet("top2-students")]
        public async Task<IActionResult> GetTop2Student()
        {
            var students = await _studentService.GetTop2Student();
            return Ok(students);
        }
    }
}
