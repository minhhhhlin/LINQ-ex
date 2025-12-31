using DemoWebAPI_2.DATA;
using DemoWebAPI_2.DTO;
using DemoWebAPI_2.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DemoWebAPI_2.Service
{
    public class ClassService : IClassService
    {
        private readonly SchoolDbContext _context;
        public ClassService(SchoolDbContext context)
        {
            _context = context;
        }

        public async Task AddClass(CreateClassDto dto)
        {
            var classes = new Class
            {
                 Name = dto.Name
            };
            _context.Classes.Add(classes);
            await  _context.SaveChangesAsync();
        }

        public Task<ClassDto> CheckClassAny()
        {
            var classes = _context.Classes
                .Where(c => !c.Students.Any())
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .FirstOrDefaultAsync();
            return classes;
        }

        public Task<ClassDto> CheckClassTheMostStudents()
        {
            var classWithMostStudents = _context.Classes
                .OrderByDescending(c => c.Students.Count)
                .Take(1)
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .FirstOrDefaultAsync();
            return classWithMostStudents;
        }

        public Task<List<ClassDto>> GetAllClassAndNumber()
        {
            var classes = _context.Classes
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name + " (" + c.Students.Count + " students)"
                })
                .ToListAsync();
            return classes;
        }

        public async Task<List<ClassDto>> GetAllClasses()
        {
            var classes = await _context.Classes
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync();
            return classes;
        }

        public async Task<ClassDto> GetById(int id)
        {
            var classEntity = await _context.Classes
                .Where(c => c.Id == id)
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .FirstOrDefaultAsync();
            return classEntity;
        }

        public Task<List<ClassDto>> GetClassAverageGPA()
        {
            var classAverages = _context.Classes
                .Select(c => new ClassDto
                {
                    Id = c.Id,
                    Name = c.Name + " (Avg GPA: " + c.Students.Average(s => s.GPA).ToString("F2") + ")"
                })
                .ToListAsync();
            return classAverages;
        }

        public async Task<List<StudentDto>> GetStudentsByClassId(int classId)
        {
            var students = await _context.Students
                .Where(s => s.ClassId == classId)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    FullName = s.FullName,
                    ClassName = s.Class.Name,
                    Age = s.Age,
                    GPA = s.GPA,

                })
                .ToListAsync();
            return students;
        }
    }
}
