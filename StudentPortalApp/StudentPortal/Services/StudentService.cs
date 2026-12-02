using StudentPortal.Models;
using StudentPortal.Repositories;

namespace StudentPortal.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<bool> RegisterStudent(RegisterViewModel model)
        {
            var existingStudent = await _studentRepository.GetStudentByUsername(model.Username);
            if (existingStudent != null){
                return false;
            }
            var students = await _studentRepository.GetAllStudents();
            var student = new Student
            {
                Name = model.Name,
                Username = model.Username,
                Password = model.Password,
                Department = model.Department
            };

            await _studentRepository.AddStudent(student);
            return true;
        }

        public async Task<Student> LoginStudent(LoginViewModel model)
        {
            var student = await _studentRepository.GetStudentByUsername(model.Username);
            if (student == null){
                return null;
            }
            if (student.Password == model.Password)
            {
              return student;
            }
            return null;
        }
    }
}