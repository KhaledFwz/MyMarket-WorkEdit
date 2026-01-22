using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class Payment_method
    {
        public int Id { get; set; }
        public string? MethodName { get; set; }

        // relation (payment)
        public virtual ICollection<Payment> Payments { get; set; } = new HashSet<Payment>();

    }
}
