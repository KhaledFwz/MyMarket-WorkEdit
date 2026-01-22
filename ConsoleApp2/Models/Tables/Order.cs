using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class Order
    {   
        public int Id { get; set; }
        public DateTime CreatedAt   { get; set; }
        public decimal TotalAmount { get; set; }
        public string? Status { get; set; }

        // relations (User) 
        public int UserId { get; set; }
        public virtual User User { get; set; }

        // relations (OrderItem) 
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

        // relations (Payment)
        public virtual Payment? Payment { get; set; }

    }
}
