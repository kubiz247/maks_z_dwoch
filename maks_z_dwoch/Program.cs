using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace maks_z_dwoch
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int max(int a, int b)
            {
                if (a < b)
                {
                    return b;
                }
                return a;
            }
            Console.WriteLine(max(5, 3));
            Console.WriteLine(max(3, 10));
            Console.WriteLine(max(7, 7));

            int max2(int a, int b)
            {
                return a > b ? a : b;
            }
            Console.WriteLine(max2(5, 3));
            Console.WriteLine(max2(3, 10));
            Console.WriteLine(max2(7, 7));

            int max3(int a, int b) {
                if (a > b)
                {
                
                    return a;
                }
                else
                {
                    return b;
                }
            }
            Console.WriteLine(max3(5, 3));
            Console.WriteLine(max3(3, 10));
            Console.WriteLine(max3(7, 7));

            int max4(int a , int b)
            {
                if (a>=b)
                {
                    return a;
                } return b;
            }
            Console.WriteLine(max4(5, 3));
            Console.WriteLine(max4(3, 10));
            Console.WriteLine(max4(7, 7));
        }
    }
}
