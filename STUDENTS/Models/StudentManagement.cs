using System.Text.Json;

namespace STUDENTS.Models;

class StudentManagement
{
    private const string FilePath = "../../../students.json";
    private const string UsersFilePath = "../../../users.json";
    private List<Student> students = new List<Student>();
    private List<Faculty> faculties = new List<Faculty>();
    private List<User> users = new List<User>();

    public StudentManagement()
    {
        faculties.Add(new Faculty(1, "Computer Science"));
        faculties.Add(new Faculty(2, "Engineering"));
        faculties.Add(new Faculty(3, "Business"));
        faculties.Add(new Faculty(4, "Law"));
        faculties.Add(new Faculty(5, "Medicine"));
    }

    public bool UsernameExists(string userName)
    {
        return users.Any(u => u.UserName == userName);
    }


    public User Register(string userName, string password)
    {
        int id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;
        User user = new User(id, userName, password);
        users.Add(user);

        SaveUsers();
        return user;
    }

    public bool Login(string userName, string password)
    {
        return users.Any(u => u.UserName == userName && u.Password == password);
    }

    public void SaveUsers()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;

        File.WriteAllText(UsersFilePath, JsonSerializer.Serialize(users, options));
        Console.WriteLine("Saved to: " + Path.GetFullPath(UsersFilePath));
    }

    public void LoadUsers()
    {
        Console.WriteLine("Loading from: " + Path.GetFullPath(UsersFilePath));

        if (File.Exists(UsersFilePath))
        {
            List<User>? loaded = JsonSerializer.Deserialize<List<User>>(File.ReadAllText(UsersFilePath));

            if (loaded != null)
            {
                users = loaded;
            }
        }

        Console.WriteLine("Users loaded: " + users.Count);
    }

    public List<Faculty> GetFaculties()
    {
        return faculties;
    }

    public void Add(string name, int rollNumber, char grade, Faculty faculty)
    {
        Student student = new Student(name, rollNumber, grade, faculty);
        student.Id = GetNextStudentId();
        students.Add(student);

        Save();
    }

    private int GetNextStudentId()
    {
        return students.Count == 0 ? 1 : students.Max(s => s.Id) + 1;
    }

    public bool RollNumberExists(int rollNumber)
    {
        return students.Any(s => s.RollNumber == rollNumber);
    }

    public Student Find(int rollNumber)
    {
        return students.FirstOrDefault(s => s.RollNumber == rollNumber);
    }

    public List<Student> GetAll()
    {
        return students;
    }

    public bool UpdateGrade(int rollNumber, char newGrade)
    {
        Student student = Find(rollNumber);

        if (student == null)
        {
            return false;
        }

        student.UpdateGrade(newGrade);

        Save();
        return true;
    }

    public bool Delete(int rollNumber)
    {
        Student student = Find(rollNumber);

        if (student == null)
        {
            return false;
        }

        students.Remove(student);

        Save();
        return true;
    }

    public List<Student> SearchByName(string text)
    {
        return students
            .Where(s => s.Name.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public List<Student> GetSorted(string sortBy)
    {
        if (sortBy == "name")
        {
            return students.OrderBy(s => s.Name).ToList();
        }

        if (sortBy == "grade")
        {
            return students.OrderBy(s => s.Grade).ToList();
        }

        return students.OrderBy(s => s.RollNumber).ToList();
    }

    public List<Student> SearchByFaculty(Faculty faculty)
    {
        return students
            .Where(s => s.FacultyId == faculty.Id)
            .ToList();
    }

    public List<Student> GetByGrade(char grade)
    {
        return students.Where(s => s.Grade == grade).ToList();
    }

    public void Save()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;

        string json = JsonSerializer.Serialize(students, options);
        File.WriteAllText(FilePath, json);
    }


    public Student FindById(int id)
    {
        return  students.FirstOrDefault(s => s.Id == id);
    }
    public void Load()
    {
        if (!File.Exists(FilePath))
        {
            return;
        }

        string json = File.ReadAllText(FilePath);
        List<Student> ?loaded = JsonSerializer.Deserialize<List<Student>>(json);

        if (loaded != null)
        {
            students = loaded;

            foreach (Student student in students)
            {
                if (student.Id == 0)
                {
                    student.Id = GetNextStudentId();
                }

                Faculty saved = student.Faculty;
                student.Faculty = faculties.FirstOrDefault(f => f.Name == saved?.Name) ?? saved;
            }

            Save();
        }
    }
}