using Ocean;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace At_day__at_night
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.Yellow;

            /*Oceanarium oceanarium = new Oceanarium();
            Console.WriteLine(oceanarium.Info());
            oceanarium.InfoAboutAnimal();*/

            Category<string> electro = new Category<string>("Електроника");
            electro.Products.Add(new Product<string>("Laptop", 1200, DateTime.Now.AddDays(-10), "Asus"));
            electro.Products.Add(new Product<string>("PC", 800, DateTime.Now.AddDays(-20), "ROG"));
            electro.Products.Add(new Product<string>("Mouse", 400, DateTime.Now.AddDays(-5), "Lenovo"));
            electro.Products.Add(new Product<string>("Audio", 200, DateTime.Now.AddDays(-15), "Fantech"));
            foreach (var product in electro)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} - Добавлен в: {product.DateAdded.ToShortDateString()} - Item: {product.Item}");
            }
            Console.WriteLine("сорт за ценой");
            var filterforPrice = electro.SortForPrice(300, 1000);
            foreach (var product in filterforPrice)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} - Добавлен в: {product.DateAdded.ToShortDateString()} - Item: {product.Item}");
            }
            Console.WriteLine("сорт за датой");
            var filterforDate = electro.SortForDate(DateTime.Now.AddDays(-15));
            foreach (var product in filterforDate)
            {
                Console.WriteLine($"{product.Name} - ${product.Price} - Добавлен в: {product.DateAdded.ToShortDateString()} - Item: {product.Item}");//
            }
            
        }
    }
}