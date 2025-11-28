using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gulkhan8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int Sum(params int[] numbers)
            {
                int s = 0;
                foreach (int n in numbers) s += n;
                return s;
            }

            Console.WriteLine(Sum(1, 2, 3));
            Console.WriteLine(Sum(10, 20));
            Console.WriteLine(Sum());


        }
    }
}
