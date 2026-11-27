using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Laboratorio14.Models;

public class Course
{
    [Key] public int IdCourse { get; set; }
    [MaxLength(45)] public string Name { get; set; } = "";
    public int Credit { get; set; }
    [JsonIgnore] public List<Enrollment> Enrollments { get; set; } = new();
}

public class Grade
{
    [Key] public int IdGrade { get; set; }
    [MaxLength(45)] public string Name { get; set; } = "";
    [MaxLength(45)] public string Description { get; set; } = "";
    [JsonIgnore] public List<Student> Students { get; set; } = new();
}

public class Student
{
    [Key] public int IdStudent { get; set; }
    public int GradeIdGrade { get; set; }
    [JsonIgnore] public Grade? Grade { get; set; }
    [MaxLength(45)] public string FirstName { get; set; } = "";
    [MaxLength(45)] public string LastName { get; set; } = "";
    [MaxLength(45)] public string Phone { get; set; } = "";
    [MaxLength(45)] public string Email { get; set; } = "";
    [JsonIgnore] public List<Enrollment> Enrollments { get; set; } = new();
}

public class Enrollment
{
    [Key] public int IdEnrollment { get; set; }
    public int StudentIdStudent { get; set; }
    public int CourseIdCourse { get; set; }
    public DateTime Date { get; set; }
    [JsonIgnore] public Student? Student { get; set; }
    [JsonIgnore] public Course? Course { get; set; }
}

// ---------- Requests ----------
public record CourseRequest(string Name, int Credit);
public record GradeRequest(string Name, string Description);
public record StudentRequest(int Grade, string FirstName, string LastName, string Phone, string Email);
public record ContactRequest(int Id, string Phone, string Email);
public record PersonalRequest(int Id, string FirstName, string LastName);
public record StudentListRequest(int IdGrade, List<StudentRequest> Students);
public record CourseListRequest(List<int> Courses);
public record EnrollRequest(int IdStudent, List<int> Courses);
