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
        
        FullTimeStudent fulltimestudent = new FullTimeStudent(
            1002,
            "Emily Davis",
            "emily.davis@example.com"
        );

        PartTimeStudent parttimestudent = new PartTimeStudent(
            1003,
            "David Wilson",
            "david.wilson@example.com",
            20
        );

       List<Person> people = new List<Person> { instructor, student, fulltimestudent, parttimestudent };

        for (int i = 0; i < people.Count; i++)
        {
            Console.WriteLine();
            people[i].DisplayDetails();
        }

        student.Enrol(course1);
        student.Enrol(course2);

        //Console.WriteLine();
        //student.DisplayDetails();

        //Console.WriteLine();
        //course1.DisplayCourseDetails();

        //Console.WriteLine();
        //instructor.DisplayDetails();

        Console.ReadLine();
    }
}