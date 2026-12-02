using StudentPortal.Models;

namespace StudentPortal.Services;

public interface IStudentService{
    Task<bool> RegisterStudent(RegisterViewModel model);
    Task<Student> LoginStudent(LoginViewModel model);
}
