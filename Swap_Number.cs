using System;
using System.Collections.Generic;
using System.Text;

namespace Lecture_One
{
    internal class Swap_Number
    {
        static int a = 10, b = 20, temp;

        internal static void Swap()
        {
            temp = a;
            a = b;
            b = temp;

            Console.WriteLine("The Value of a is {0} & b is {1}", a, b);
        }
    }
}
