using StudentPortal.Models;
using StudentPortal.Helpers;

namespace StudentPortal.Repositories;
public class StudentRepository : IStudentRepository
{
    private readonly string _filePath;

    public StudentRepository()
    {
        _filePath = @"E:\Projects\dotnet\StudentPortalApp\StudentPortal\Data\students.json";
    }

    public async Task<List<Student>> GetAllStudents()
    {
        return await PersistManager.LoadData<Student>(_filePath);
    }

    public async Task<Student> GetStudentByUsername(string username)
    {
        List<Student> students = await PersistManager.LoadData<Student>(_filePath);;
        for (int i = 0; i < students.Count; i++)
        {
            if (students[i].Username == username)
            {
                return students[i];
            }
        }
        return null;
        // return students.FirstOrDefault(s => s.Username == username);

    }
    public async Task AddStudent(Student student)
    {
        var students = await GetAllStudents();
        students.Add(student);
        await PersistManager.SaveData<Student>(_filePath, students);
    }
}
