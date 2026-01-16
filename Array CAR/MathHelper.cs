using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_CAR
{
    public static class MathHelper
    {
        public static int a { get; set; }
        public static int b { get; set; }

        public static int Add(int a, int b)
        {
            return a + b;
        }
        public static int Subtract(int a, int b)
        {
            return a - b;
        }
        public static int Divided(int a, int b)
        {
            if (b == 0)
            {
                Console.WriteLine("Sifira bolme olmaz");
                return 0;
            }
            else
            {
                return a/b;
            }


        }


    }
}
