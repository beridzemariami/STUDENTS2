using STUDENTS.Models;

StudentManagement manager = new StudentManagement();

try
{
    manager.Load();
}
catch (Exception ex)
{
    Error("Could not read students: " + ex.Message);
    return;
}

try
{
    manager.LoadUsers();
}
catch (Exception ex)
{
    Error("Could not read users: " + ex.Message);
    return;
}

if (Authenticate())
{
    StartProgram();
}


bool Authenticate()
{
    while (true)
    {
        Title("\nWELCOME");
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Log in");
        Console.WriteLine("3. Exit");
        Console.Write("Choose an option: ");
        string ?choice = Console.ReadLine();

        if (choice == "1")
        {
            Register();
        }
        else if (choice == "2")
        {
            string userName = ReadText("Enter username: ");
            string password = ReadText("Enter password: ");

            if (manager.Login(userName, password))
            {
                Success("Welcome!");
                return true;
            }

            Error("Wrong username or password!");
        }
        else if (choice == "3")
        {
            return false;
        }
        else
        {
            Error("Invalid option!");
        }
    }
}

void Register()
{
    string userName = ReadText("Enter username: ");

    if (manager.UsernameExists(userName))
    {
        Error("Username already exists!");
        return;
    }

    string password = ReadText("Enter password: ");
    User user = manager.Register(userName, password);

    Success("Registration successful! Now log in.");
    Console.WriteLine($"Your ID: {user.Id}");
}

void StartProgram()
{
    bool running = true;

    while (running)
    {
        Title("\nSTUDENT MANAGEMENT SYSTEM");
        Console.WriteLine("1. Add New Student");
        Console.WriteLine("2. View All Students");
        Console.WriteLine("3. Search by Roll Number");
        Console.WriteLine("4. Search by Name");
        Console.WriteLine("5. Search by Faculty");
        Console.WriteLine("6. Update Student Grade");
        Console.WriteLine("7. Delete Student");
        Console.WriteLine("8. Statistics");
        Console.WriteLine("9. Search by ID");
        Console.WriteLine("10. Exit");
        Console.Write("Choose an option: ");
        string ?choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                AddStudent();
                break;
            case "2":
                ViewStudents();
                break;
            case "3":
                SearchByRollNumber();
                break;
            case "4":
                SearchByName();
                break;
            case "5":
                SearchByFaculty();
                break;
            case "6":
                UpdateStudentGrade();
                break;
            case "7":
                DeleteStudent();
                break;
            case "8":
                ShowStatistics();
                break;
            case "9":
                SearchById();
                break;
            case "10":
                running = false;
                Console.WriteLine("Goodbye!");
                break;
            default:
                Error("Invalid option!");
                break;
        }
    }
}

void AddStudent()
{
    string name = ReadText("Enter name: ");

    Console.Write("Enter roll number: ");
    int rollNumber;

    while (!int.TryParse(Console.ReadLine(), out rollNumber)
           || rollNumber <= 0
           || manager.RollNumberExists(rollNumber))
    {
        Error("Invalid or already existing roll number!");
        Console.Write("Enter roll number again: ");
    }

    char grade = ReadGrade("Enter grade (A-F): ");
    Faculty faculty = ChooseFaculty();

    manager.Add(name, rollNumber, grade, faculty);
    Success("Student added successfully!");
}

void ViewStudents()
{
    if (manager.GetAll().Count == 0)
    {
        Console.WriteLine("No students found!");
        return;
    }

    Console.WriteLine("Sort by:");
    Console.WriteLine("1. Roll number");
    Console.WriteLine("2. Name");
    Console.WriteLine("3. Grade (best first)");
    Console.Write("Choose: ");
    string ?choice = Console.ReadLine();

    string sortBy = "roll";

    if (choice == "2")
    {
        sortBy = "name";
    }
    else if (choice == "3")
    {
        sortBy = "grade";
    }

    foreach (Student student in manager.GetSorted(sortBy))
    {
        student.DisplayInfo();
    }
}

void SearchByRollNumber()
{
    Student student = AskForStudent();

    if (student != null)
    {
        student.DisplayInfo();
    }
}

void SearchById()
{
    Console.Write("Enter student ID: ");

    if (!int.TryParse(Console.ReadLine(), out int id))
    {
        Error("Invalid number!");
        return;
    }

    Student student = manager.FindById(id);

    if (student == null)
    {
        Error("Student not found!");
        return;
    }

    student.DisplayInfo();
}

void SearchByName()
{
    string text = ReadText("Enter name (or part of it): ");
    List<Student> found = manager.SearchByName(text);

    if (found.Count == 0)
    {
        Error("No students found with that name!");
        return;
    }

    foreach (Student student in found)
    {
        student.DisplayInfo();
    }
}

void SearchByFaculty()
{
    Faculty faculty = ChooseFaculty();
    List<Student> found = manager.SearchByFaculty(faculty);

    if (found.Count == 0)
    {
        Error($"No students in {faculty.Name}!");
        return;
    }

    Title($"\nSTUDENTS IN {faculty.Name.ToUpper()}");

    foreach (Student student in found)
    {
        student.DisplayInfo();
    }
}

void UpdateStudentGrade()
{
    Student student = AskForStudent();

    if (student == null)
    {
        return;
    }

    char newGrade = ReadGrade("Enter new grade (A-F): ");
    manager.UpdateGrade(student.RollNumber, newGrade);
    Success("Grade updated successfully!");
}

void DeleteStudent()
{
    Student student = AskForStudent();

    if (student == null)
    {
        return;
    }

    student.DisplayInfo();
    Console.Write("Delete this student? (Y/N): ");
    string answer = (Console.ReadLine() ?? "").ToUpper();

    if (answer == "Y")
    {
        manager.Delete(student.RollNumber);
        Success("Student deleted.");
    }
    else
    {
        Console.WriteLine("Cancelled.");
    }
}

void ShowStatistics()
{
    List<Student> all = manager.GetAll();

    if (all.Count == 0)
    {
        Console.WriteLine("No students found!");
        return;
    }

    Title("\nSTATISTICS");
    Console.WriteLine($"Total students: {all.Count}");

    foreach (char grade in "ABCDEF")
    {
        int count = manager.GetByGrade(grade).Count;
        Console.WriteLine($"{grade}: {new string('#', count)} ({count})");
    }

    Console.WriteLine("\nStudents per faculty:");

    foreach (Faculty faculty in manager.GetFaculties())
    {
        Console.WriteLine($"- {faculty.Name}: {manager.SearchByFaculty(faculty).Count}");
    }

    List<Student> topStudents = manager.GetByGrade('A');

    if (topStudents.Count == 0)
    {
        Console.WriteLine("\nNo students with grade A yet.");
        return;
    }

    Console.WriteLine("\nTop students (grade A):");

    foreach (Student student in topStudents)
    {
        Console.WriteLine($"- {student.Name}");
    }
}

Faculty ChooseFaculty()
{
    List<Faculty> faculties = manager.GetFaculties();
    Console.WriteLine("Choose a faculty:");

    for (int i = 0; i < faculties.Count; i++)
    {
        Console.WriteLine($"{i + 1}. {faculties[i].Name}");
    }

    Console.Write("Faculty number: ");
    int number;

    while (!int.TryParse(Console.ReadLine(), out number)
           || number < 1
           || number > faculties.Count)
    {
        Console.Write("Invalid number. Enter again: ");
    }

    return faculties[number - 1];
}

Student AskForStudent()
{
    Console.Write("Enter roll number: ");

    if (!int.TryParse(Console.ReadLine(), out int rollNumber))
    {
        Error("Invalid number!");
        return null;
    }

    Student student = manager.Find(rollNumber);

    if (student == null)
    {
        Error("Student not found!");
    }

    return student;
}

string ReadText(string message)
{
    Console.Write(message);
    string? text = Console.ReadLine();

    while (string.IsNullOrWhiteSpace(text))
    {
        Console.Write("It cannot be empty. Try again: ");
        text = Console.ReadLine();
    }

    return text;
}

char ReadGrade(string message)
{
    Console.Write(message);
    char grade;

    while (!char.TryParse(Console.ReadLine(), out grade)
           || !"ABCDEF".Contains(char.ToUpper(grade)))
    {
        Console.Write("Invalid grade. Enter again: ");
    }

    return char.ToUpper(grade);
}

void Success(string text)
{
    Console.WriteLine(text);
}

void Error(string text)
{
    Console.WriteLine(text);
}

void Title(string text)
{
    Console.WriteLine(text);
}