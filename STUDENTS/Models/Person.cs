namespace STUDENTS.Models;

class Person
{
    public int Id { get; set; }
    public string Name { get; set; }

    public Person(string name)
    {
        Name = name;
    }

    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Name: {Name}");
    }
}
