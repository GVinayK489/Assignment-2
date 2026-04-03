using System;
using AssignmentSystem;

public abstract class Assignment
{
    private string name;
    private DateTime releaseDate;
    private DateTime submissionDeadline;
    private float contribution;

    public string GetName()
    {
        return name;
    }

    public void SetName(string value)
    {
        name = value;
    }

    public DateTime GetReleaseDate()
    {
        return releaseDate;
    }

    public void SetReleaseDate(DateTime value)
    {
        releaseDate = value;
    }

    public DateTime GetSubmissionDeadline()
    {
        return submissionDeadline;
    }

    public void SetSubmissionDeadline(DateTime value)
    {
        submissionDeadline = value;
    }

    public float GetContribution()
    {
        return contribution;
    }

    public void SetContribution(float value)
    {
        contribution = value;
    }

    public Assignment()
    {
        name = "Assignment";
        releaseDate = new DateTime(2025, 3, 24);
        submissionDeadline = releaseDate.AddDays(28);
        contribution = 100;
    }

    public Assignment(string _name, DateTime _releaseDate, DateTime _submissionDeadline, float _contribution)
    {
        if (_name == "")
            name = "Assignment";
        else
            name = _name;

        if (_releaseDate < new DateTime(2025, 1, 1))
            releaseDate = new DateTime(2025, 1, 1);
        else
            releaseDate = _releaseDate;

        if (_submissionDeadline < new DateTime(2025, 1, 1))
            submissionDeadline = new DateTime(2025, 1, 1);
        else
            submissionDeadline = _submissionDeadline;

        if (_contribution < 0 || _contribution > 100)
            contribution = 100;
        else
            contribution = _contribution;
    }
}
    class Program
{
    static void Main(string[] args)
    {
        Exam a = new Exam();

        Console.WriteLine("Assignment Name: " + a.GetName());
        Console.WriteLine("Release Date: " + a.GetReleaseDate().ToShortDateString());
        Console.WriteLine("Submission Deadline: " + a.GetSubmissionDeadline().ToShortDateString());
        Console.WriteLine("Contribution: " + a.GetContribution());

        a.SetName("Assignment of Vinay Kumar - StudentID 21369232");
        a.SetReleaseDate(new DateTime(2026, 2, 23));
        a.SetSubmissionDeadline(new DateTime(2026, 4, 5));
        a.SetContribution(50);

        Console.WriteLine("\nAfter Changes:");
        Console.WriteLine("Assignment Name: " + a.GetName());
        Console.WriteLine("Release Date: " + a.GetReleaseDate().ToShortDateString());
        Console.WriteLine("Submission Deadline: " + a.GetSubmissionDeadline().ToShortDateString());
        Console.WriteLine("Contribution: " + a.GetContribution());

        Console.WriteLine("\nFive Assignments:");

        Exam a1 = new Exam("Test 1", new DateTime(2025, 1, 1), new DateTime(2025, 2, 1), 100,"CM101", new DateTime(2025, 2, 1, 10, 0, 0 ));
        Exam a2 = new Exam("Test 2", new DateTime(2025, 2, 1), new DateTime(2025, 3, 1), 50, "CM102", new DateTime(2025, 3, 1, 10, 0, 0));
        Exam a3 = new Exam("Test 3", new DateTime(2025, 3, 1), new DateTime(2025, 4, 1), 100,"CM103", new DateTime(2025, 4, 1, 10, 0, 0));
        Exam a4 = new Exam("Test 4", new DateTime(2025, 4, 1), new DateTime(2025, 5, 1), 75, "CM104", new DateTime(2025, 5, 1, 10, 0, 0));
        Exam a5 = new Exam("Test 5", new DateTime(2025, 5, 1), new DateTime(2025, 6, 1), 25, "CM105", new DateTime(2025, 6, 1, 10, 0, 0));

        Console.WriteLine("Test 1");
        Console.WriteLine("Name: " + a1.GetName());
        Console.WriteLine("Release: " + a1.GetReleaseDate());
        Console.WriteLine("Deadline: " + a1.GetSubmissionDeadline());
        Console.WriteLine("Marks: " + a1.GetContribution());
        Console.WriteLine();

        Console.WriteLine("Test 2");
        Console.WriteLine("Name: " + a2.GetName());
        Console.WriteLine("Release: " + a2.GetReleaseDate());
        Console.WriteLine("Deadline: " + a2.GetSubmissionDeadline());
        Console.WriteLine("Marks: " + a2.GetContribution());
        Console.WriteLine();

        Console.WriteLine("Test 3");
        Console.WriteLine("Name: " + a3.GetName());
        Console.WriteLine("Release: " + a3.GetReleaseDate());
        Console.WriteLine("Deadline: " + a3.GetSubmissionDeadline());
        Console.WriteLine("Marks: " + a3.GetContribution());
        Console.WriteLine();

        Console.WriteLine("Test 4");
        Console.WriteLine("Name: " + a4.GetName());
        Console.WriteLine("Release: " + a4.GetReleaseDate());
        Console.WriteLine("Deadline: " + a4.GetSubmissionDeadline());
        Console.WriteLine("Marks: " + a4.GetContribution());
        Console.WriteLine();

        Console.WriteLine("Test 5");
        Console.WriteLine("Name: " + a5.GetName());
        Console.WriteLine("Release: " + a5.GetReleaseDate());
        Console.WriteLine("Deadline: " + a5.GetSubmissionDeadline());
        Console.WriteLine("Marks: " + a5.GetContribution());
        Console.WriteLine();

        Console.WriteLine("\nAssignments using Array:");

        Exam[] arr = new Exam[2];

        arr[0] = new Exam("Assignment 1", new DateTime(2025, 2, 26), new DateTime(2025, 4, 11), 50, "CM201", new DateTime(2025, 4, 11, 10, 0, 0));
        arr[1] = new Exam("Assignment 2", new DateTime(2025, 2, 26), new DateTime(2025, 4, 20), 50, "CM202", new DateTime(2025, 4, 20, 10, 0, 0));

        float total = 0;

        for (int i = 0; i < arr.Length; i++)
        {
            Console.WriteLine(arr[i].GetName() + " " + arr[i].GetReleaseDate().ToShortDateString() + " " + arr[i].GetSubmissionDeadline().ToShortDateString() + " " + arr[i].GetContribution());
            total += arr[i].GetContribution();
        }

        Console.WriteLine("Overall Contribution: " + total);

        
        Exam exam1 = new Exam();

        exam1.SetName("In-class exam");
        exam1.SetReleaseDate(new DateTime(2025, 2, 26));
        exam1.SetSubmissionDeadline(new DateTime(2025, 4, 11));
        exam1.SetContribution(50);
        exam1.SetExamDateTime(new DateTime(2025, 4, 8, 10, 0, 0));
        exam1.SetRoom("CM210");

        exam1.DisplayDetails();

        

        CourseWork cw1 = new CourseWork();

        cw1.SetName("Assignment 2");
        cw1.SetReleaseDate(new DateTime(2025, 2, 26));
        cw1.SetSubmissionDeadline(new DateTime(2025, 4, 20));
        cw1.SetContribution(50);
        cw1.SetSubmissionType("Report with initial code");

       cw1.DisplayDetails();


        CourseWork cw2 = new CourseWork();
        cw2.inputCourseWork();
        cw2.DisplayDetails();




    }
}




