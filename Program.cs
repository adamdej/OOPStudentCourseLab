class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Student Course Management System");
        Console.WriteLine("================================");

        Instructor instructor = new Instructor(
            1,
            "Sarah Johnson",
            "sarah.johnson@example.com",
            "Software Testing"
        );

        Course course1 = new Course(
            101,
            "Object-Oriented Programming with C#",
            instructor,
            6,
            "Beginner"
        );

        Course course2 = new Course(
            102,
            "Introduction to Test Automation",
            instructor,
            8,
            "Intermediate"
        );

        Student student = new Student(
            1001,
            "Michael Brown",
            "michael.brown@example.com"
        );

        student.Enrol(course1);
        student.Enrol(course2);

        Console.WriteLine();
        student.DisplayDetails();

        Console.WriteLine();
        course1.DisplayCourseDetails();

        Console.WriteLine();
        instructor.DisplayDetails();

        Console.ReadLine();
    }
}