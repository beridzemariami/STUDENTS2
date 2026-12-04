namespace STUDENTS.Models;

class Student : Person
{
    public int Id { get; set; }
    public Faculty Faculty { get; set; }
    public int FacultyId => Faculty?.Id ?? 0;
    public int RollNumber { get; private set; }
    public char Grade { get; private set; }

    public Student(string name, int rollNumber, char grade, Faculty faculty)
        : base(name)
    {
        RollNumber = rollNumber;
        Grade = char.ToUpper(grade);
        Faculty = faculty;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Student ID: {Id}, Roll Number: {RollNumber}, Grade: {Grade}, Faculty: {Faculty?.Name} (ID: {FacultyId})");
    }

    public void UpdateGrade(char newGrade)
    {
        Grade = newGrade;
    }
}