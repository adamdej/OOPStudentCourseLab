
public class FullTimeStudent : Student
{

	public string StudyMode { get; set; } = "Full-time";

    public FullTimeStudent(int studentId, string name, string email)
		: base(studentId, name, email)
	{
    }
    public override void DisplayDetails()
    {
        Console.WriteLine("Full-time Student Details");
        Console.WriteLine("------------------------");
        Console.WriteLine($"Study Mode: {StudyMode}");
        base.DisplayDetails();
    }
}
