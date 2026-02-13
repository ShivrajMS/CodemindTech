using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class Operators
    {
        public static void Main(String[] z)
        {
            int a = 21;
            int b = 12;

            Console.WriteLine("Arithmatic operator");

            Console.WriteLine("Addition=" + (a + b));
            Console.WriteLine("Subtraction=" + (a - b));
            Console.WriteLine("multiplication=" + (a * b));
            Console.WriteLine("division=" + (a / b));
            Console.WriteLine("mod=" + (a % b));

            Console.WriteLine("Comparision operator");

            Console.WriteLine("a==b" + (a == b));
            Console.WriteLine("a>=b" + (a >= b));
            Console.WriteLine("a<=b" + (a <= b));
            Console.WriteLine("a>b" + (a > b));
            Console.WriteLine("a<b" + (a < b));
            Console.WriteLine("a!=b" + (a != b));

            bool x = false;
            bool y = true;

            Console.WriteLine("Logical Operator");
            Console.WriteLine("x&& y:" +(x && y));
            Console.WriteLine("x|| y:" + (x ||y));
            Console.WriteLine("x !x y:" + (!x ));

            Console.WriteLine("ternery operator");

            String result = (a > b) ? "a is greater than b" : "b is greater or equal";
            Console.WriteLine(result);


        }
    }
}
