namespace InventorySystem
{
    internal class Program
    {

        const int numberProduct = 50;
        static string[,] Inventory = new string[numberProduct, 3];
        static int productCount = 0;
        static void Main(string[] args)

        {

            //1)add product
            //2)update product
            //3)view product(id,name,quantity,price)
            //4)exit

            while (true)
            {
                Console.WriteLine("\r\n");
                Console.WriteLine("welcome to inventory system,enter your choice");
                Console.WriteLine("========================");
                Console.WriteLine("\r\n1)add product\r\n2)view product(id,name,quantity,price)\r\n3)update product\r\n4)exit");

                string userInput = Console.ReadLine();

                int choice = Convert.ToInt32(userInput);
                //int choise = int.Parse(userInput);

                switch (choice)

                {
                    case 1:
                        //add product
                        AddProduct();
                        break;
                    case 2:                       
                        //view product(id,name,quantity,price)
                        ViewProduct();
                        break;
                    case 3:
                        //update product
                        UpdateProduct();
                        break;
                    case 4:
                        //exit
                        Environment.Exit(0);
                        break;

                }
            }

        }

        private static void AddProduct()
        {
            Console.WriteLine("enter product name");
            string name = Console.ReadLine();

            Console.WriteLine("enter product quantity");
            string quantity = Console.ReadLine();

            Console.WriteLine("enter product price");
            string price = Console.ReadLine();

            Inventory[productCount, 0] = name;
            Inventory[productCount, 1] = quantity;
            Inventory[productCount, 2] = price;

            productCount++;
            Console.WriteLine("product added successfully");
        }

        private static void ViewProduct()
        {
            if (productCount > 0)
            {
                for (int i = 0; i < productCount; i++)
                {
                    Console.WriteLine($"product id :{i} product name :{Inventory[i, 0]} product quantity:{Inventory[i, 1]} product price :{Inventory[i, 2]}");

                }

            }


        }


        private static void UpdateProduct()
        {
            Console.WriteLine("enter product name to update");
           string searchProduct= Console.ReadLine();
            int productId = -1;

            if (productCount > 0)
            {
                for (int i = 0; i < productCount; i++)
                {
                    if (Inventory[i, 0] == searchProduct)
                    {
                        productId = i;
                        break;
                    }
                    else 
                    {
                        Console.WriteLine("\r\n Sorry, product not found!");
                    }
                }

                if (productId != -1)
                {
                    Console.WriteLine("enter the new quantity");
                    string newQuantity = Console.ReadLine();

                    Inventory[productId, 1] = newQuantity;
                    Console.WriteLine("quantitity updated sucessfully");
                }
            }

            else 
            {

                Console.WriteLine("product not found !");
            
            }
        
        }
    }
}
