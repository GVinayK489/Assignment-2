using System;

namespace AssignmentSystem
{
    public class Exam : Assignment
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

        public Exam(string _name, DateTime _releaseDate, DateTime _submissionDeadline, float _contribution, string _room, DateTime _examDateTime)
        {
            SetName(_name);
            SetReleaseDate(_releaseDate);
            SetSubmissionDeadline(_submissionDeadline);
            SetContribution(_contribution);

            room = _room;
            examDateTime = _examDateTime;
        }

        public string GetRoom() => room;
        public void SetRoom(string value) => room = value;

        public DateTime GetExamDateTime() => examDateTime;
        public void SetExamDateTime(DateTime value) => examDateTime = value;

        public void DisplayDetails()
        {
            Console.WriteLine("\nExam:");
            Console.WriteLine("Name: " + GetName());
            Console.WriteLine("Release: " + GetReleaseDate());
            Console.WriteLine("Deadline: " + GetSubmissionDeadline());
            Console.WriteLine("Contribution: " + GetContribution());
            Console.WriteLine("Room: " + room);
            Console.WriteLine("Exam Date: " + examDateTime);
        }
    }

    public class CourseWork : Assignment, IInputCourseWork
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

        public CourseWork(string _name, DateTime _releaseDate, DateTime _submissionDeadline, float _contribution, string _type)
        {
            SetName(_name);
            SetReleaseDate(_releaseDate);
            SetSubmissionDeadline(_submissionDeadline);
            SetContribution(_contribution);

            submissionType = _type;
        }

        public string GetSubmissionType() => submissionType;
        public void SetSubmissionType(string value) => submissionType = value;

        public void DisplayDetails()
        {
            Console.WriteLine("\nCoursework:");
            Console.WriteLine("Name: " + GetName());
            Console.WriteLine("Release: " + GetReleaseDate());
            Console.WriteLine("Deadline: " + GetSubmissionDeadline());
            Console.WriteLine("Contribution: " + GetContribution());
            Console.WriteLine("Type: " + submissionType);
        }

        public void inputCourseWork()
        {
            Console.WriteLine("Enter CourseWork Name:");
            SetName(Console.ReadLine());

            Console.WriteLine("Enter Submission Type:");
            SetSubmissionType(Console.ReadLine());

            Console.WriteLine("Enter Release Date:");
            DateTime rDate;
            while (!DateTime.TryParse(Console.ReadLine(), out rDate))
                Console.WriteLine("Invalid date, try again:");
            SetReleaseDate(rDate);

            Console.WriteLine("Enter Deadline:");
            DateTime sDate;
            while (!DateTime.TryParse(Console.ReadLine(), out sDate))
                Console.WriteLine("Invalid date, try again:");
            SetSubmissionDeadline(sDate);

            Console.WriteLine("Enter Contribution:");
            float c;
            while (!float.TryParse(Console.ReadLine(), out c))
                Console.WriteLine("Invalid number:");
            SetContribution(c);
        }
    }
}
