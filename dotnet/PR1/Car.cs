using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace PR1
{
    internal class Car
    {
        string make, model, fuel;
        int year, hp;

        public Car(string make,string model,string fuel,int year, int hp)
        {
            this.make = make;
            this.model = model;
            this.fuel = fuel;
            this.year = year;
            this.hp = hp;
        }

        public void Display()
        {
            Console.WriteLine("Make: " + make );
            Console.WriteLine("Model: " + model );
            Console.WriteLine("fuel: " + fuel );
            Console.WriteLine("Year: " + year );
            Console.WriteLine("Horse Power: " + hp );
        }
    }
}
