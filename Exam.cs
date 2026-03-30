using AssignmentSystem;

public class Exam : Assignment, IModule
{
    private string room;
    private DateTime examDateTime;

    public Exam()
    {
        SetName("Exam");
        SetReleaseDate(new DateTime(2025, 1, 1));
        SetSubmissionDeadline(new DateTime(2025, 1, 28));
        SetContribution(100);

        room = "CM000";
        examDateTime = DateTime.Now;
    }



    public void DisplayDetails()
    {
        Console.WriteLine("\nExam:");
        Console.WriteLine("Exam Name:" + GetName());
        Console.WriteLine("Room:" + GetRoom());
        Console.WriteLine("Exam Date:" + GetExamDateTime());
    }

    public string GetRoom()
    {
        return room;
    }

    public void SetRoom(string value)
    {
        room = value;
    }

    public DateTime GetExamDateTime()
    {
        return examDateTime;
    }

    public void SetExamDateTime(DateTime value)
    {
        examDateTime = value;
    }

    public Exam(string _name, DateTime _releaseDate, DateTime _submissionDeadline, float _contribution)
    {
        SetName(_name);
        SetReleaseDate(_releaseDate);
        SetSubmissionDeadline(_submissionDeadline);
        SetContribution(_contribution);
    }



}

public class CourseWork : Assignment, IModule
{
    private string submissionType;


    public CourseWork()
    {
        SetName("CourseWork");
        SetReleaseDate(new DateTime(2025, 1, 1));
        SetSubmissionDeadline(new DateTime(2025, 1, 28));
        SetContribution(100);

        submissionType = "Unknown";
    }



    public string GetSubmissionType()
    {
        return submissionType;
    }

    public void SetSubmissionType(string value)
    {
        submissionType = value;
    }

    public void DisplayDetails()
    {
        Console.WriteLine("\nCoursework:");
        Console.WriteLine("Coursework Name:" + GetName());
        Console.WriteLine("Submission Type:" + GetSubmissionType());
    }


    public void inputCourseWork()
    {
        Console.WriteLine("Enter CourseWork Name:");
        string name = Console.ReadLine();
        SetName(name);

        Console.WriteLine("Enter Submission Type:");
        string type = Console.ReadLine();
        SetSubmissionType(type);

        Console.WriteLine("Enter Release Date (yyyy-mm-dd):");
        DateTime rDate = DateTime.Parse(Console.ReadLine());
        SetReleaseDate(rDate);

        Console.WriteLine("Enter Submission Deadline (yyyy-mm-dd):");
        DateTime sDate = DateTime.Parse(Console.ReadLine());
        SetSubmissionDeadline(sDate);

        Console.WriteLine("Enter Contribution:");
        float c = float.Parse(Console.ReadLine());
        SetContribution(c);
    }

}
