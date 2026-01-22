using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp2.Models.Tables
{
    public class User
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }

        // relations 
        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();

    }
}
