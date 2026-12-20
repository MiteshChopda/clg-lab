using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Security.Principal;

namespace PR1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // **************************************************************************************
            //Console.WriteLine("Pr 1:");
            //Faculty f = new Faculty();
            //f.GetFacultyDetails();
            //f.DisplayFacultyDetails();

            // **************************************************************************************
            // Console.WriteLine("Pr 2:");
            // int n = 2;
            // Employee[] e = new Employee[n];

            // for (int i = 0; i < e.Length ; i++)
            // {
            //     e[i] = new Employee();
            //     e[i].GetEmployeeDetails();
            // }

            // for (int i = 0; i < e.Length ; i++)
            // {
            //     Console.WriteLine();
            //     e[i].DisplayEmployeeDetails();
            // }
            // Console.ReadLine();


            // **************************************************************************************
            // Console.WriteLine("Pr 3:");

            // Car c = new Car("abc", "def", "petrol", 2013, 500);
            // c.Display();

            // **************************************************************************************
            // Console.WriteLine("Pr 4:");
            // List<CartItem> cart = new List<CartItem>();
            // int id = - 1;
            // int choice = 1;
            // do
            // {
            //     Console.WriteLine("1. Add item");
            //     Console.WriteLine("2. Remove item");
            //     Console.WriteLine("3. View item");
            //     Console.WriteLine("4. Calculate cart");
            //     Console.WriteLine("5. Apply discount");
            //     Console.WriteLine("0. Exit");
            //     Console.Write("Enter choice Number:\n>>>");
            //     choice = Convert.ToInt16(Console.ReadLine());

            //     switch (choice)
            //     {
            //         case 1:
            //             Console.WriteLine("Enter item id:");
            //             id = Convert.ToInt32(Console.ReadLine());
            //             Console.WriteLine("Enter item name:");
            //             string nm = Console.ReadLine();
            //             Console.WriteLine("Enter item price:");
            //             double price = Convert.ToDouble(Console.ReadLine());
            //             Console.WriteLine("Enter item quantity:");
            //             int Q = Convert.ToInt32(Console.ReadLine());
            //             CartItem item = new CartItem();
            //             item.id = id;
            //             item.name = nm;
            //             item.price = price;
            //             item.Q = Q;
            //             cart.Add(item);
            //             Console.WriteLine(nm + " added to cart.");
            //             break;
            //         case 2:
            //             Console.WriteLine("Enter an Id to remove:");
            //             id = Convert.ToInt32(Console.ReadLine());
            //             CartItem x = cart.Find(x=> x.id == id);
            //             cart.Remove(x);
            //             Console.Write("Find() result: " + x);
            //             break;
            //         case 3:
            //             Console.WriteLine("CART ITEMS:");
            //             foreach(CartItem itm in cart)
            //             {
            //                 itm.Display();
            //             }
            //             Console.WriteLine();
            //             break;
            //         case 4:
            //             Console.Write("\t\tCart Total is: ");
            //             Console.WriteLine(GetTotal(cart)) ;
            //             break;

            //         case 5:
            //             Console.WriteLine("How much Discount?:");
            //             double discount = Convert.ToDouble(Console.ReadLine());
            //             double total = GetTotal(cart);
            //             double totalAfterDisc = total - total*(discount/100);
            //             Console.Write("\t\tTotal after discount: " + totalAfterDisc);
            //             break;

            //         default:
            //             break;
            //     }

            // } while (choice != 0);

            // **************************************************************************************
            // Console.WriteLine("Pr 5:");
        }

        public static double GetTotal(List<CartItem> cart)
        {
            double total = 0;
            foreach (CartItem itm in cart)
            {
                total += itm.GetAmount();
            }
            return total;
        }
    }
}
