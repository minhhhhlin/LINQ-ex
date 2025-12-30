namespace DemoWebAPI_2.DTO
{
    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public double GPA { get; set; }
        public string ClassName { get; set; }
    }

    public class StudentCreateDto
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public double GPA { get; set; }
        public int ClassId { get; set; }
    }
}
