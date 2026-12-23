using System.Collections.Generic;

namespace Lab4.Models;

public class Student
{
    public int StudentId { get; set; }

    public string FullName { get; set; }

    public List<Subject> Subjects { get; set; }
}
