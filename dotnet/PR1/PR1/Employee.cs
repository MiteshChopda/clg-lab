using System;
using System.Collections.Generic;
using System.Text;

namespace PR1
{
    internal class Employee
    {
        int id;
        string name,dept, designation;

        public void GetEmployeeDetails()
        {
            Console.WriteLine("Enter Employee ID:");
            id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter Employee Name:");
            name = Console.ReadLine();
            Console.WriteLine("Enter Employee Department:");
            dept = Console.ReadLine();
            Console.WriteLine("Enter Employee Designation:");
            designation= Console.ReadLine();
        }
        public void DisplayEmployeeDetails()
        {
            Console.WriteLine("Employee ID: " + id);
            Console.WriteLine("Employee Name: " + name);
            Console.WriteLine("Employee Department: " + dept);
            Console.WriteLine("Employee Designation: " + designation);
        }
    }
}
