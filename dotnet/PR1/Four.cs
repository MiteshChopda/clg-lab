


namespace PR1
{
    internal class Four
    {
        public static void Run()
        {
            Console.WriteLine("Pr 4:");
            List<CartItem> cart = new List<CartItem>();
            int id = - 1;
            int choice = 1;
            do
            {
                Console.WriteLine("1. Add item");
                Console.WriteLine("2. Remove item");
                Console.WriteLine("3. View item");
                Console.WriteLine("4. Calculate cart");
                Console.WriteLine("5. Apply discount");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter choice Number:\n>>>");
                choice = Convert.ToInt16(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter item id:");
                        id = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Enter item name:");
                        string nm = Console.ReadLine();
                        if(nm==null) return;
                        Console.Write("Enter item price:");
                        double price = Convert.ToDouble(Console.ReadLine());
                        Console.Write("Enter item quantity:");
                        int Q = Convert.ToInt32(Console.ReadLine());
                        CartItem item = new CartItem
                        {
                            id = id,
                            name = nm,
                            price = price,
                            Q = Q
                        };
                        cart.Add(item);
                        Console.WriteLine("\t" + nm + " added to cart.");
                        break;
                    case 2:
                        Console.Write("Enter an Id to remove:");
                        id = Convert.ToInt32(Console.ReadLine());
                        CartItem x = cart.Find(x=> x.id == id);
                        cart.Remove(x);
                        Console.WriteLine("\t" + x.name + " removed from cart.");
                        break;
                    case 3:
                        Console.WriteLine("CART ITEMS:");
                        foreach(CartItem itm in cart)
                        {
                            itm.Display();
                            Console.WriteLine("\t___________________");
                        }
                        Console.WriteLine();
                        break;
                    case 4:
                        Console.Write("\t\tCart Total is: ");
                        Console.WriteLine(GetTotal(cart)) ;
                        break;

                    case 5:
                        Console.Write("How much Discount?:");
                        double discount = Convert.ToDouble(Console.ReadLine());
                        double total = GetTotal(cart);
                        double totalAfterDisc = total - total*(discount/100);
                        Console.WriteLine("\t\tTotal after discount: " + totalAfterDisc);
                        break;

                    default:
                        break;
                }

            } while (choice != 0);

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

