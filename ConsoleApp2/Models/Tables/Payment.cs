using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class Payment
    {
        public int Id { get; set; }
        public decimal? Amount { get; set; }
        public DateTime PaidAt { get; set; }

        // relation (payment_method) 
        public int Payment_methodId { get; set; }
        public virtual Payment_method Payment_Method { get; set; }

        // realtion (order)
        public int OrderId { get; set; }
        public virtual Order Order { get; set; }

        // relation (Receipt) 
        public virtual Receipt? Receipt { get; set; }
    }
}
