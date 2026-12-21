using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Security.Principal;

namespace PR1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Run practical for lab 2: (1-5):");
            int choice = Convert.ToInt16(Console.ReadLine());
            switch (choice){
                case 1:
                    One.Run();
                    break;
                case 2:
                    Two.Run();
                    break;
                case 3:
                    Three.Run();
                    break;
                case 4:
                    Four.Run();
                    break;
                case 5:
                    Five.Run();
                    break;
                default:
                    Console.WriteLine("1-5 allowed only");
                    break;
            }
        }

    }
}
