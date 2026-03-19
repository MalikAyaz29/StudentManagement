using StudentManagement.Models;
using System.Net.Http.Json;

namespace StudentManagement.Services
{
    public class StudentService
    {
        private readonly HttpClient _http;
        public List<Student> Students { get; set; } = new();

        public StudentService(HttpClient http) => _http = http;

        public async Task LoadStudents()
        {
            try
            {
                // Pura URL dene ki bajaye sirf file ka naam likhein
                // Ye automatically aapke chalte hue project ke wwwroot mein file dhoonde ga
                var data = await _http.GetFromJsonAsync<List<Student>>("Student.json");

                if (data != null)
                {
                    Students = data;
                }
            }
            catch (Exception ex)
            {
                // Agar ab bhi error aaye toh yahan debug message show hoga
                Console.WriteLine($"Error loading data: {ex.Message}");
            }
        }
        public void AddStudent(Student s) => Students.Add(s);

        public void RemoveStudent(int id) => Students.RemoveAll(x => x.Id == id);

        public void UpdateStudent(Student updated)
        {
            var s = Students.FirstOrDefault(x => x.Id == updated.Id);
            if (s != null)
            {
                s.Name = updated.Name;
                s.Age = updated.Age;
                s.Department = updated.Department;
            }
        }
    }
}
