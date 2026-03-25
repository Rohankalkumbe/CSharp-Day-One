using System;
using System.Collections.Generic;
using System.Text;

namespace Lecture_One
{
    internal class SI
    {
        static Double p, r, t, si;

        internal void Getdata()
        {
            Console.WriteLine("Enter Principal Amount");
            p = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter Rate of Interest");
            r = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter Time in Years");
            t = Convert.ToDouble(Console.ReadLine());
        }

        internal void Simple_Interest()
        {
            si = (p * r * t) / 100;
            Console.WriteLine("Total Simple Interest is {0}", si);
        }
    }
}
