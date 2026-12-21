using System;
using System.Collections.Generic;
using System.Text;

namespace PR1
{
    internal class Faculty
    {
        int id, age;
        string name;
        double weight, height;

        public void GetFacultyDetails()
        {
            Console.WriteLine("Enter Faculty ID:");
            id = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter faculty Name:");
            name = Console.ReadLine();
            Console.WriteLine("Enter faculty Age:");
            age = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Enter faculty Weight:");
            weight = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter faculty Height:");
            height = Convert.ToDouble(Console.ReadLine());
            
        }
        public void DisplayFacultyDetails()
        {
            Console.WriteLine("Name: "+ name);
            Console.WriteLine("Age: "+ age);
            Console.WriteLine("ID: "+ id);
            Console.WriteLine("Height: "+ height);
            Console.WriteLine("Weight: "+ weight);
            
        }
    }
}
