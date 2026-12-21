

namespace PR1
{
    internal class Three
    {
        public static void Run()
        {
            Console.WriteLine("Pr 3:");
            Car c = new Car("abc", "def", "petrol", 2013, 500);
            c.Display();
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

