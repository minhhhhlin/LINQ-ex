using DemoWebAPI_2.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DemoWebAPI_2.Service
{
    public interface IStudentService
    {
        Task UpdateStudent(int id, StudentCreateDto dto);
        Task AddStedent(StudentCreateDto dto);
        Task<List<StudentDto>> GetStudentByAge(int age);
        Task<List<StudentDto>> GetAllStudents();
        Task<List<StudentDto>> GetStudentByGPA(double gpa);
        Task<List<StudentDto>> GetStudentByName(string name);
        Task<object> CountStudent(); 
        Task<List<StudentDto>> GetStudentsByAgeAndGPA();
        Task<List<StudentDto>> GetStudentOrderByDescending();
        Task<List<StudentDto>> GetTop3Students();
        Task<List<StudentDto>> GetStudentsByClassId();
        Task<bool> CheckStudentGPA();
        Task<StudentDto> GetStudentByFullName(string fullName);
        Task<List<StudentDto>> GetStudentsByNameOrClassName(string name, string classname);
        Task<List<StudentDto>> GetStudentsWithPagination(int page, int pagesize);
        Task<List<StudentDto>> GetStudent(string name, double gpa, int page, int pagesize);
        Task<List<StudentDto>> GetTop1GpaInClass(int classId);
        Task<StudentDto> GetStudentGpaHigherThanClassAverage();
        Task<List<StudentDto>> GetTop2Student();
        
    }
}
