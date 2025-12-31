using DemoWebAPI_2.DATA;
using DemoWebAPI_2.DTO;
using DemoWebAPI_2.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DemoWebAPI_2.Service
{
    public class StudentService : IStudentService
    {
        private readonly SchoolDbContext _context;
        public StudentService(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task AddStedent(StudentCreateDto dto)
        {
            var student = new Student
            {
                FullName = dto.FullName,
                Age = dto.Age,
                GPA = dto.GPA,
                ClassId = dto.ClassId
            };
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CheckStudentGPA()
        {
            var exists = await _context.Students
                .AnyAsync(s => s.GPA < 2.0);
            return exists;
        }

        public async Task<object> CountStudent()
        {
            var total = await _context.Students
                .CountAsync();
            return total;
        }

        public async Task<List<StudentDto>> GetAllStudents()
        {
            var students = await _context.Students
                .Include(s => s.Class)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;    
        }

        public Task<List<StudentDto>> GetStudent(string name, double gpa, int page, int pagesize)
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Where(s => s.FullName.Contains(name) && s.GPA >= gpa)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }

        public async Task<List<StudentDto>> GetStudentByAge(int age)
        {
            var student = await _context.Students
                .Include(s => s.Class)
                .Where(s => s.Age > age)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return student;
        }

        public Task<StudentDto> GetStudentByFullName(string fullName)
        {
            var student = _context.Students
                .Include(s => s.Class)
                .Where(s => s.FullName == fullName)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).FirstOrDefaultAsync();
            return student;
        }

        public Task<List<StudentDto>> GetStudentByGPA(double gpa)
        {
            var student = _context.Students
                .Include(s => s.Class)
                .Where(s => s.GPA >= gpa)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return student;
        }

        public Task<List<StudentDto>> GetStudentByName(string name)
        {
            var student = _context.Students
                .Include(s => s.Class)
                .Where(s => s.FullName.Contains(name))
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return student;
        }

        public async Task<StudentDto> GetStudentGpaHigherThanClassAverage()
        {
            var averGpa = await _context.Students.AverageAsync(s => s.GPA);
            var student = await _context.Students
                .Include(s => s.Class)
                .Where(s => s.GPA > averGpa)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).FirstOrDefaultAsync();
            return student; 
        }

        public Task<List<StudentDto>> GetStudentOrderByDescending()
        {
            var students = _context.Students
                .Include(s => s.Class)
                .OrderByDescending(s => s.GPA)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }

        public Task<List<StudentDto>> GetStudentsByAgeAndGPA()
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Where(s => s.Age > 18 && s.GPA >= 2.5)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }

        public Task<List<StudentDto>> GetStudentsByClassId()
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Where(s => s.Class.Id == 2)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }

        public Task<List<StudentDto>> GetStudentsByNameOrClassName(string name, string classname)
        {
            if(name != null)
            {
                var studentsByName = _context.Students
                    .Include(s => s.Class)
                    .Where(s => s.FullName.Contains(name))
                    .Select(s => new StudentDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        Age = s.Age,
                        GPA = s.GPA,
                        ClassName = s.Class.Name
                    }).ToListAsync();
                return studentsByName;
            }
            else
            {
                var studentsByClassName = _context.Students
                    .Include(s => s.Class)
                    .Where(s => s.Class.Name.Contains(classname))
                    .Select(s => new StudentDto
                    {
                        Id = s.Id,
                        FullName = s.FullName,
                        Age = s.Age,
                        GPA = s.GPA,
                        ClassName = s.Class.Name
                    }).ToListAsync();
                return studentsByClassName;
            }
        }

        public Task<List<StudentDto>> GetStudentsWithPagination(int page, int pagesize)
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Skip((page - 1) * pagesize)
                .Take(pagesize)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }

        public Task<List<StudentDto>> GetTop1GpaInClass(int classId)
        {
            var students = _context.Students
                .Include(s => s.Class)
                .Where(s => s.ClassId == classId)
                .OrderByDescending(s => s.GPA)
                .Take(1)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;    
        }

        public Task<List<StudentDto>> GetTop2Student()
        {
            var students = _context.Students
                .Include(s => s.Class)
                .OrderByDescending(s => s.GPA)
                .Take(2)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }

        public Task<List<StudentDto>> GetTop3Students()
        {
            var students = _context.Students
                .Include(s => s.Class)
                .OrderByDescending(s => s.GPA)
                .Take(3)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    Age = s.Age,
                    GPA = s.GPA,
                    ClassName = s.Class.Name
                }).ToListAsync();
            return students;
        }
        
        
        
        public async Task UpdateStudent(int id, StudentCreateDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                student.FullName = dto.FullName;
                student.Age = dto.Age;
                student.GPA = dto.GPA;
                student.ClassId = dto.ClassId;
                await _context.SaveChangesAsync();
            }

        }
    }
}
