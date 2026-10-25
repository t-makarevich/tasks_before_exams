/* 
This is a test task:
Student Course Management System

This program should
- store students
- store courses
- enroll students into courses?
- calculate statistics
- generate reports

mostly it is used for me to practice collections, LINQ, lambda expressions, classes and interfaces (among other things)
*/
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

public interface IReportGenerator
{
    public void GenerateReport(/* List<Student> values, List<Enrollment> enrollments */)
    {
    }
}
public class StudentsReportGenerator : IReportGenerator
{
    public void GenerateReport(List<Student> students, List<Enrollment> enrollments)
    {
        //string[,] studentsList = new string[students.Count, 2];
        foreach (var student in students)
        {
            foreach (var enrollment in enrollments)
            {
                if (student.Name == enrollment.Student)
                {
                    Console.WriteLine($"{student.Name}'s score is {enrollment.Score}. Result: {(enrollment.Score >= 60 ? "Passed" : "Failed")}.");
                }
            }
        }
    }
}
public class Student
{
    private static int s_idSeed = 1;
    public int Id;
    public string Name;
    public int Age;
    public bool IsActive;

    public Student(string name, int age, bool isActive)
    {
        if (age < 0)
        {
            throw new ArgumentOutOfRangeException("Age cannot be negative.");
        }
        if (name == null)
        {
            throw new ArgumentNullException("Name should not be null.");
        }
        this.Id = s_idSeed;
        s_idSeed++;

        this.Name = name;
        this.Age = age;
        this.IsActive = isActive;
    }
}

public class Course
{
    private static int s_idSeed = 1;
    public int Id;
    public string Title;
    public ExistingCategories Category;
    public enum ExistingCategories
    {
        Programming,
        Database,
        Testing
    }

    public Course(string title, ExistingCategories category)
    {
        if (title == null)
        {
            throw new ArgumentNullException("Title should not be null!");
        }
        this.Id = s_idSeed;
        s_idSeed++;

        this.Title = title;
        this.Category = category;
    }
}

public class Enrollment
{
    public string Student;
    public string Course;
    public int Score;

    public Enrollment(Student student, Course course, int score)
    {
        if (score < 0 || score > 100)
        {
            throw new ArgumentOutOfRangeException("Scores should be from 0 to 100!");
        }
        this.Student = student.Name;
        this.Course = course.Title;
        this.Score = score;
    }
}
class Program
{
    static void Main()
    {
        Random random = new Random();

        //setting up input data and displaying it for comparison
        List<Student> students = new List<Student>
        {
            new Student("Anne", 22, true),
            new Student("John", 25, true),
            new Student("Kate", 20, true),
            new Student("Mike", 28, false),
            new Student("Sarah", 19, true)
        };
        try
        {
            Student missing = new Student(null, 10, false);
        }
        catch (ArgumentNullException)
        {
            Console.WriteLine("No info about student!");
        }

        Console.WriteLine("\nAll students:");
        foreach (var student in students)
        {
            Console.WriteLine($"{student.Name}, age {student.Age}, {(student.IsActive ? "currently active" : "currently not active")}");
        }

        Console.WriteLine("\n-------------------------------------------------------------\n");

        List<Course> courses = new List<Course>
        {
            new Course("C#", Course.ExistingCategories.Programming),
            new Course("SQL", Course.ExistingCategories.Database),
            new Course("API Testing", Course.ExistingCategories.Testing)
        };

        Console.WriteLine("Available courses:");
        foreach (var course in courses)
        {
            Console.WriteLine($"{course.Title} - {course.Category}");
        }
        Console.WriteLine("\n-------------------------------------------------------------\n");

        List<Enrollment> enrollments = new List<Enrollment>();
        for (int i = 0; i < students.Count; i++)
        {
            enrollments.Add(new Enrollment(students[i], courses[random.Next(courses.Count)], random.Next(101)));
        }

        Console.WriteLine("Enrollments:");
        foreach (var enrollment in enrollments)
        {
            Console.WriteLine($"{enrollment.Student} enrolled for {enrollment.Course}. Score: {enrollment.Score}");
        }

        Console.WriteLine("\n-------------------------------------------------------------\n");

        ReturnActiveStudents(students);
        Console.WriteLine("\n-------------------------------------------------------------\n");
        HighScoreStudents(enrollments);
        Console.WriteLine("\n-------------------------------------------------------------\n");
        SortDescending(enrollments);
        Console.WriteLine("Average scores: " + AverageScores(enrollments));
        Console.WriteLine("\n-------------------------------------------------------------\n");
        GroupByCourse(enrollments);
        StudentsReportGenerator report = new StudentsReportGenerator();
        report.GenerateReport(students, enrollments);

        void GroupByCourse(List<Enrollment> enrollments)
        {
            var groupStudents =
                from student in enrollments
                group student by student.Course;

            Console.WriteLine("Students by courses:");
            foreach (var group in groupStudents)
            {
                Console.WriteLine(group.Key);
                foreach (var person in group)
                {
                    Console.WriteLine($"   - {person.Student}");
                }
            }
        }

        double AverageScores(List<Enrollment> enrollments)
        {
            double scoresSum = 0;
            foreach (var enrollment in enrollments)
            {
                scoresSum += enrollment.Score;
            }
            return scoresSum / enrollments.Count;
        }

        void SortDescending(List<Enrollment> enrollments)
        {
            var students = enrollments
                .OrderByDescending(enrollment => enrollment.Score)
                .Select(enrollment => $"{enrollment.Student} - {enrollment.Score}");

            Console.WriteLine("Scores in descending order:");
            foreach (var student in students)
            {
                Console.WriteLine(student);
            }
        }

        void HighScoreStudents(List<Enrollment> enrollments)
        {
            var highScorers = enrollments
                .Where(enrollment => enrollment.Score > 80)
                .Select(enrollment => $"{enrollment.Student} - {enrollment.Score}");

            if (highScorers.Count() > 0)
            {
                Console.WriteLine("High score students:");
                foreach (var student in highScorers)
                {
                    Console.WriteLine(student);
                }
            }
            else
            {
                Console.WriteLine("No student scored higher than 80 points.");
            }
        }

        void ReturnActiveStudents(List<Student> students)
        {
            var activeStudents =
                from student in students
                where student.IsActive
                select student.Name;

            Console.WriteLine("Active students:");
            foreach (var student in activeStudents)
            {
                Console.WriteLine(student);
            }
        }
    }
}