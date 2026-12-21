

using System.ComponentModel.DataAnnotations;

namespace PR1
{
    internal class Five
    {
        public static void Run()
        {
            Dictionary<string, Product> inventory = new Dictionary<string, Product>(); 

            Console.WriteLine("1. add product");
            Console.WriteLine("2. update product");
            Console.WriteLine("3. remove product");
            Console.WriteLine("4. search product");
            Console.WriteLine("5. generate bill");
            int choice = 0;
            do{
                Console.Write(">>>");
                choice = Convert.ToInt16(Console.ReadLine());
                switch(choice){
                    case -1:
                        AddDummyData(inventory);
                        break;
                    case 1:
                        AddProduct(inventory);
                        break;
                    case 2:
                        UpdateProduct(inventory);
                        break;
                    case 3:
                        RemoveProduct(inventory);
                        break;
                    case 4:
                        FindProduct(inventory);
                        break;
                    case 5:
                        GenerateBill(inventory);
                        break;
                    case 0:
                        break;
                }
            }while(choice!=0);
        }

        public static void AddProduct(Dictionary<string,Product> inventory){
            Console.Write("Enter product id:");
            string id  = Console.ReadLine();
            Console.Write("Enter product name:");
            string name  = Console.ReadLine();
            Console.Write("Enter product price:");
            double price  = Convert.ToDouble(Console.ReadLine());
            Console.Write("Enter product quantity:");
            int quantity  = Convert.ToInt32(Console.ReadLine());
            inventory.Add(id,new Product(name, price, quantity));
            Console.WriteLine("Product added to inventory.");
        }
        public static void UpdateProduct(Dictionary<string,Product> inventory){
            ListInventory(inventory);
            Console.Write("Enter product id to update:");
            string id = Console.ReadLine();
            foreach(var (i, product) in inventory){
                if(i.Equals(id)){
                    Console.Write("Enter new stock:");
                    int newQuantity = Convert.ToInt32(Console.ReadLine());
                    product.quantity = newQuantity;
                    return;
                }
            }
        }
        public static void RemoveProduct(Dictionary<string,Product> inventory){
            ListInventory(inventory);
            Console.Write("Enter product id to remove:");
            string id = Console.ReadLine();
            foreach(var (i, product) in inventory){
                if(i.Equals(id)){
                    inventory.Remove(i);
                    return;
                }
            }
        }
        public static void FindProduct(Dictionary<string,Product> inventory){
            Console.Write("Enter product id to search:");
            string id = Console.ReadLine();
            foreach(var (i, product) in inventory){
                if(i.Equals(id)){
                    Console.WriteLine($"{id} found!");
                    product.Display();
                    return;
                }
            }
        }
        public static void GenerateBill(Dictionary<string,Product> inventory){
            ListInventory(inventory);
            Dictionary<string, int> cart = new Dictionary<string, int>();
            string pid ="";
            int quantity=0;
            Console.WriteLine("Enter 0 to exit");
            do{
                Console.Write("enter product id:");
                pid = Console.ReadLine();
                if(pid.Equals("0")){
                    break;
                }
                Console.Write("enter product quantity:");
                quantity = Convert.ToInt16(Console.ReadLine());
                cart.Add(pid, quantity);

            }while(!pid.Equals("0") && quantity!=0);

            double total = 0;
            Console.WriteLine("***************************************");
            Console.WriteLine("\tBill");
            Console.WriteLine("***************************************");
            Console.WriteLine($"{"id",3}|{"product name",20}|{"price",5}|{"quantity",8}");
            Console.WriteLine("----------------------------------------");
            foreach(var (id, product) in inventory){
                var q  = cart.GetValueOrDefault(id,0);
                if(0 != q){
                    Console.WriteLine($"{id,3}|{product.name,20}|{product.price,5}|{product.quantity,8}");
                    total += product.price * (product.quantity<q? product.quantity : q);
                }
            }
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"{total,39}");
        }
        public static void AddDummyData(Dictionary<string,Product> inventory){
            
            inventory.Add("p1", new Product("xyz",4,2));
            inventory.Add("p2", new Product("pqr",5,3));
        }
        public static void ListInventory(Dictionary<string,Product> inventory){
            foreach(var (i, product) in inventory){
                Console.WriteLine($"{i} : {product.name}");
            }
        }
    }
}
