using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    public class Product
    {

        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Category { get; set; } 
        public double Price { get; set; }
        public int Stock { get; set; }
        public static List<Product> SearchProducts(List<Product> products, Func<Product,bool> filter)
        {
            List<Product> result = new List<Product>();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }

            }
            return result;
        }
        public static void printlist(List<Product> products)
        {
            foreach (var product in products)
            {
                Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Category: {product.Category}, Price: {product.Price}, Stock: {product.Stock}");
            }
        }
        public static void Printreport(List<Product> products, Action<Product> action)
        {
            foreach(var product in products)
                action(product);

        }


    }
}
