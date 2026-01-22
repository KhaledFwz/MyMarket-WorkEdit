using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        public decimal PriceAtPurchase { get; set; }

        // relations (order)
        public int OrderId { get; set; }
        public  virtual Order Order { get; set; }


        // relation (Product)
        public int ProductId    { get; set; }
        public virtual Product Product { get; set; }
    }
}
