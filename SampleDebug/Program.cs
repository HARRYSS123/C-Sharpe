using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SampleDebug
{
    internal class Program
    {
        static void Main(string[] args)
        {

            addtion(20, 30);
            subtraction(30, 10);
            

        }

        static void addtion(int a, int b)
        {
            int c = a + b;
            Console.WriteLine("Adition is " + c);
        }

        static void subtraction(int a,int b)
        {
            int d = a - b;
            Console.WriteLine("sub is " + d);
        }
    }
}
