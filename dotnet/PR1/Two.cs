
namespace PR1
{
    internal class Two
    {
        public static void Run()
        {
            Console.WriteLine("Pr 2:");
            int n = 2;
            Employee[] e = new Employee[n];

            for (int i = 0; i < e.Length ; i++)
            {
                e[i] = new Employee();
                e[i].GetEmployeeDetails();
            }

            for (int i = 0; i < e.Length ; i++)
            {
                Console.WriteLine();
                e[i].DisplayEmployeeDetails();
            }
            Console.ReadLine();
        }
    }
}

