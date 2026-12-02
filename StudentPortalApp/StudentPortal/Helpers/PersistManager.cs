using System.Text.Json;

namespace StudentPortal.Helpers;

public static class PersistManager
{
    public static async Task<List<Student>> LoadData<Student>(string filePath)
    {
        if (!File.Exists(filePath))
        {
            return new List<Student>();
        }

        string json = await File.ReadAllTextAsync(filePath);
        var data = JsonSerializer.Deserialize<List<Student>>(json);
        return data;
    }

    public static async Task SaveData<Student>(string filePath, List<Student> data)
    {
        string json = JsonSerializer.Serialize(data);
        await File.WriteAllTextAsync(filePath, json);
    }
}
