using System;
using System.Collections.Generic;
using System.Text;

namespace PR1
{
    internal class CartItem
    {
        public int id,Q;
        public string name;
        public double price;

        public double GetAmount()
        {
            return price * Q;
        }

        public void Display()
        {
            Console.WriteLine("\tItem id: " + id);
            Console.WriteLine("\tItem name: " + name);
            Console.WriteLine("\tItem price: " + price);
            Console.WriteLine("\tItem quantity: " + Q);
        }
    }
}
