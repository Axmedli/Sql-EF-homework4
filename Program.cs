using System;
using System.Linq;

class Program
{
    static void Main()
    {
        using var context = new AcademyContext();

        var faculty = new Faculties { Name = "Computer Science" };
        context.Faculties.Add(faculty);
        context.SaveChanges();

        var department = new Departments { Name = "Software Engineering", Financing = 10000m };
        context.Departments.Add(department);
        context.SaveChanges();

        var group = new Groups { Name = "CS-101", Rating = 4, Year = 2 };
        context.Groups.Add(group);
        context.SaveChanges();

        var teacher = new Teachers
        {
            FirstName = "Ali",
            LastName = "Ahmedli",
            EmploymentDate = DateTime.Now.AddYears(-5),
            Salary = 1500,
            Premium = 200,
            Groups = { group }
        };
        context.Teachers.Add(teacher);
        context.SaveChanges();

        var student = new Students
        {
            FirstName = "Murad",
            LastName = "Aliyev"
        };
        context.students.Add(student);
        context.SaveChanges();

        var allGroups = context.Groups.ToList();
        Console.WriteLine("Groups:");
        foreach (var g in allGroups)
        {
            Console.WriteLine(g);
        }

        var allTeachers = context.Teachers.ToList();
        Console.WriteLine("\nTeachers:");
        foreach (var t in allTeachers)
        {
            Console.WriteLine(t);
        }

        var allStudents = context.students.ToList();
        Console.WriteLine("\nStudents:");
        foreach (var s in allStudents)
        {
            Console.WriteLine(s);
        }
    }
}
