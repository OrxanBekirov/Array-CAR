using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_CAR
{
    public static class UserCounter
    {
        public static int TotalUser { get; set; }
        public static void RegisterUser()
        {
             
           TotalUser++;
        }

        public static void ShowCount()
        {
            Console.WriteLine($"Total User Count: {TotalUser}");
        }
    }
}
