using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ocean
{
    class Category<T> : IEnumerable<Product<T>>
    {
        public List<Product<T>> Products { get; set; }  

        public string CategoryName { get; set; }       

        public Category(string categoryName)
        {
            CategoryName = categoryName;
            Products = new List<Product<T>>();
        }

        public IEnumerator<Product<T>> GetEnumerator()
        {
            return Products.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

//
        public IEnumerable<Product<T>> SortForPrice(decimal minPrice, decimal maxPrice)
        {
            return Products.Where(p => p.Price >= minPrice && p.Price <= maxPrice);
        }

        //
        public IEnumerable<Product<T>> SortForDate(DateTime fromDate)
        {
            return Products.Where(p => p.DateAdded >= fromDate);
        }
    }


    class Product<T>
    {
        public string Name { get; set; }           
        public decimal Price { get; set; }         
        public DateTime DateAdded { get; set; }    

        public T Item { get; set; }                

        public Product(string name, decimal price, DateTime dateAdded, T item)
        {
            Name = name;
            Price = price;
            DateAdded = dateAdded;
            Item = item;
        }

        

        
    }

    
    
}
