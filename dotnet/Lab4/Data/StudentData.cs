using System.Collections.Generic;
using Lab4.Models;

namespace Lab4.Data;

public static class StudentData
{
    public static List<Student> Students = new List<Student>
    {
        new Student
        {
            StudentId = 1,
            FullName = "Rahul Patel",
            Subjects = new List<Subject>
            {
                new Subject { SubjectId = 1, SubjectName = "C#" },
                new Subject { SubjectId = 2, SubjectName = "Database" }
            }
        },

        new Student
        {
            StudentId = 2,
            FullName = "Priya Shah",
            Subjects = new List<Subject>
            {
                new Subject { SubjectId = 3, SubjectName = "Java" },
                new Subject { SubjectId = 4, SubjectName = "Python" }
            }
        },

        new Student
        {
            StudentId = 3,
            FullName = "Amit Mehta",
            Subjects = new List<Subject>
            {
                new Subject { SubjectId = 5, SubjectName = "HTML" },
                new Subject { SubjectId = 6, SubjectName = "CSS" }
            }
        },

        new Student
        {
            StudentId = 4,
            FullName = "Neha Desai",
            Subjects = new List<Subject>
            {
                new Subject { SubjectId = 7, SubjectName = "ASP.NET Core" },
                new Subject { SubjectId = 8, SubjectName = "SQL Server" }
            }
        },

        new Student
        {
            StudentId = 5,
            FullName = "Karan Joshi",
            Subjects = new List<Subject>
            {
                new Subject { SubjectId = 9, SubjectName = "JavaScript" },
                new Subject { SubjectId = 10, SubjectName = "React" }
            }
        }
    };
}
