using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqPractice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //where clause
            var evenNums = from n in nums
                           where n % 2 == 0
                           select n;
            Console.WriteLine("Even numbers from the nums array");
            foreach(var i in evenNums)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(" ");

            //OfType
            ArrayList al = new ArrayList { 1, "2", true, "String", 45.89 };
            var intRes = al.OfType<int>();
            var boolRes = al.OfType<bool>();
            var doubleRes = al.OfType<double>();
            var stringRes = al.OfType<string>();
            foreach (var i in intRes)
            {
                Console.WriteLine(i);
            }
            foreach (var i in boolRes)
            {
                Console.WriteLine(i);
            }
            foreach (var i in doubleRes)
            {
                Console.WriteLine(i);
            }
            foreach (var i in stringRes)
            {
                Console.WriteLine(i);
            }
            Console.WriteLine(" ");

            //Order by
            var ans = from n in nums
                      orderby n descending
                      select n;
            foreach(var n in ans)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine(" ");

            //join
            List<string> lt1 = new List<string>()
            {
                "1","2","3","4"
            };
            List<string> lt2 = new List<string>()
            {
                "19","2","93","4"
            };
            var res = from a in lt1
                      join b in lt2
                      on a equals b
                      select a;
            foreach( var a in res)
            {
                Console.WriteLine(a);
            }

            Console.ReadLine();
        }
    }
}
