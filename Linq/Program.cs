using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//namespace Linq

    //EVEN NUMBER
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {
//            int[] numbers = { 1, 2, 3, 4, 5, 6 };
//            var evennumbers = from n in numbers
//                              where n % 2 == 0
//                              select n;
//            foreach( var n in numbers )
//            {
//                Console.WriteLine( n );
//            }

//        }
//    }
//}






namespace Linq
{
    //ODD NUMBER
    internal class Linq
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5, 6 ,7,8,9 };

            var oddNumbers = from n in numbers
                             where n % 2 != 0
                             select n;

            Console.WriteLine("Odd Numbers:");

            foreach (var n in oddNumbers)
            {
                Console.WriteLine(n);
            }
        }
    }
}
