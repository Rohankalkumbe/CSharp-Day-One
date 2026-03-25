using System;
using System.Collections.Generic;
using System.Text;

namespace Lecture_One
{
    internal class Arith_Operation
    {
        int a, b, c;

        internal void Getdata()
        {
            Console.WriteLine("Enter First Number");
            a = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Second Number");
            b = Convert.ToInt32(Console.ReadLine());

        }

        // Addition
        internal void Add()
        {
            c = a + b;
            Console.WriteLine(c);
        }

        // Substraction
        internal void Sub()
        {
            c = a - b;
            Console.WriteLine(c);

        }

        // Multiplication
        internal void Mul()
        {
            c = a * b;
            Console.WriteLine(c);
        }

        // Division
        internal void Div()
        {
            c = a / b;
            Console.WriteLine(c);
        }
    }
}
