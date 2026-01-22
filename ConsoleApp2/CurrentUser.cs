using ConsoleApp2.Models.Tables;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace ConsoleApp2
{
    public static class CurrentUser
    {
        public static User? User { get; set; }
        public static bool IsLoggedIn => User != null;

        public static void Logout()
        {
            User = null;
        }
    }
}
