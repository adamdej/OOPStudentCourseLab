public class PartTimeStudent : Student
{

    public int HoursPerWeek { get; set; } = 30;

    public PartTimeStudent(int studentId, string name, string email, int hoursPerWeek)
        : base(studentId, name, email)
    {
        HoursPerWeek = hoursPerWeek;
    }
    public override void DisplayDetails()
    {
        Console.WriteLine("Part-time Student Details");
        Console.WriteLine("------------------------");
        Console.WriteLine($"Hours per week: {HoursPerWeek}");
        base.DisplayDetails();
    }
}