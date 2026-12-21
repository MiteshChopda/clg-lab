namespace PR1{
    internal class Product{
        public string name;
        public double price;
        public int quantity;
        public Product(string name, double price, int quantity){
            this.name = name;
            this.price = price;
            this.quantity = quantity;
        }
        public void Display(){
            Console.WriteLine($"\t{name}");
            Console.WriteLine($"\t{price}");
            Console.WriteLine($"\t{quantity}");
        }
    }
}
