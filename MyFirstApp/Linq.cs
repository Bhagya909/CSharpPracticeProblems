using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp
{
    internal class Linq
    {
        public static void Main(string[] args)
        {
            // example 1
            List<String> list = new List<String> { "apple", "hello", "banana", "purple", "bhagya" };

            var res = from l in list where l.Contains("a") select l;
            Console.WriteLine(res);
            foreach(var l in res)
            {
                Console.WriteLine(l);
            }
            Console.WriteLine();

            // example 2 : getting even numbers

            Console.WriteLine("getting even numbers and sorting the result");

            List<int> nums = new List<int>{ 1, 2, 5, 4, 6, 9, 12, 8 };

            var enums = from n in nums where n % 2 == 0 orderby n ascending select n;

            foreach(var num in enums)
            {
                Console.WriteLine(num);
            }


        }
    }
}
