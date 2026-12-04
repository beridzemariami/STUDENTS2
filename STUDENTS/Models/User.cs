namespace STUDENTS.Models;

class User : Person
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Password { get; set; }

    public User(int id, string userName, string password) : base(userName)
    {
        Id = id;
        UserName = userName;
        Password = password;
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Username: {UserName}, ID: {Id}");
    }
}