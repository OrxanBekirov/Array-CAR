using Array_CAR.Extentions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_CAR
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = 7;
            int result = num.MyInt(2);
            Console.WriteLine(result);

           
            Console.WriteLine(MathHelper.Subtract(5, 8));
            Console.WriteLine(MathHelper.Add(5, 8));
            MathHelper.Divided(7, 0);
            UserCounter.RegisterUser();
            UserCounter.RegisterUser();
            Console.WriteLine(UserCounter.TotalUser);
            UserCounter.ShowCount();
           

        }
    }
}
