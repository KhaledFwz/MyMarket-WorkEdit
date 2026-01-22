using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class Product_Category
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }

        // relations (Product) 
        public ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }
}
