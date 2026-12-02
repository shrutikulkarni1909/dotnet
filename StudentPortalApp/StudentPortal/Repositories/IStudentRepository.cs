using StudentPortal.Models;

namespace StudentPortal.Repositories;
public interface IStudentRepository
{
   Task<List<Student>> GetAllStudents();
   Task<Student> GetStudentByUsername(string username);
   Task AddStudent(Student student);
}
