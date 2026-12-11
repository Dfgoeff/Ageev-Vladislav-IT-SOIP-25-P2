using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TASK_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product laptop = new Product(1,"Laptop","Category",1200m);
            Product mouse = new Product(2, "Mouse", "Electronics", 30m);
            Product chair = new Product(3, "Chair", "Furniture", 150m);
            Product table = new Product(4, "Table", "Furniture", 300m);
            Product keyboard = new Product(5, "Keyboard", "Electronics", 80m);
            Product monitor = new Product(6, "Monitor", "Electronics", 400m);

            var products = new List<Product>();
            products.Add(laptop);
            products.Add(mouse);
            products.Add(chair);
            products.Add(table);
            products.Add(keyboard);
            products.Add(monitor);

            Order N1 = new Order(1,"Alex",1,1);
            Order N2 = new Order(2, "Maria", 2, 3);
            Order N3 = new Order(3, "Alex", 3, 2);
            Order N4 = new Order(4, "John", 4, 1);
            Order N5 = new Order(5, "Maria", 5, 2);
            Order N6 = new Order(6, "John", 2, 5);
            Order N7 = new Order(7, "Alex", 5, 1);

            var orders = new List<Order>();
            orders.Add(N1);
            orders.Add(N2);
            orders.Add(N3);
            orders.Add(N4);
            orders.Add(N5);
            orders.Add(N6);
            orders.Add(N7);

            TASK_I(ref products);
            TASK_II(ref products);
            TASK_III(ref orders);
            TASK_IV(ref products);
            TASK_V(ref products, ref orders);
        }
        static void TASK_I(ref List<Product> products)
        {
            List<Product> products_temp = products.Where(x => x.Price > 100m).ToList();
            Console.WriteLine("Products with price more then 100");
            foreach (Product product in products_temp)
            {
                Console.WriteLine($"{product.Name}: {product.Price}\n");
            }
        }
        static void TASK_II(ref List<Product> products)
        {
            List<Product> products_temp = products.OrderBy(x => x.Name).ToList();
            Console.WriteLine("Products in alphabet order:");
            foreach(Product product in products_temp)
            {
                Console.WriteLine(product.Name );
            }
        }
        static void TASK_III(ref List<Order> orders)
        {
            List<string> orders_temp = orders.Select(n => n.CustomerName).Distinct().ToList();
            Console.WriteLine("Unique customer's names:");
            foreach(string order in orders_temp)
            {
                Console.WriteLine(order);
            }
        }
        static void TASK_IV(ref List<Product> products)
        {
            var products_temp = products.GroupBy(x => x.Category);
            Console.WriteLine("Sorted products by category:");
            foreach(var group  in products_temp)
            {
                Console.WriteLine($"---{group.Key}---");
                foreach(var product in group)
                {
                    Console.WriteLine(product.Name );
                }
            }
            
        }
        static void TASK_V(ref List<Product> products, ref List<Order> orders)
        {
            var table = orders.Join(
                products,
                x => x.ProductId,
                y => y.Id,
                (x,y) => (x.CustomerName,y.Name,x.Quantity,y.Price)
                //(x,y) => new {x.ProductId, y.Id}
                );
            foreach(var t in table)
            {
                Console.WriteLine($"{t}");
            }
        }
    }
}
