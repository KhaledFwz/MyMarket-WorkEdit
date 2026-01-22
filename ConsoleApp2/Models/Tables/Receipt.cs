using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class Receipt
    {
        public int Id { get; set; }
        public DateTime IssuedAt { get; set; }
        public string? Notes { get; set; }
        public string? ReceiptFilePath { get; set; }

        // relation (Payment) 
        public int PaymentId { get; set; }
        public virtual Payment? Payment { get; set; }
    }
}
