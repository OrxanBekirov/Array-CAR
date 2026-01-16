using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array_CAR.Extentions
{
    internal static class Extention
    {
        public static int MyInt(this int num, int num2)
        {
            int result = 1;

            for (int i = 0; i < num2; i++)
            {
                result *= num;
            }

            return result;
        }
    }
}
