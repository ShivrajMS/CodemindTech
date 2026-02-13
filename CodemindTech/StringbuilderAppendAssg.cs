using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class StringbuilderAppendAssg
    {
        static void Main()
        {
            StringBuilder sb=new StringBuilder();

            Console.WriteLine("----------TASK 1 ---------");
            sb.Append("hello ");
            sb.Append("this ");
            sb.Append("is ");
            sb.Append("Stringbuilder append ");
            sb.Append("operation");

            Console.WriteLine(sb.ToString());

            Console.WriteLine("----------TASK 2--------");

            sb.Replace("operation", "PROGRAMM");
            Console.WriteLine(sb.ToString());

            Console.WriteLine("------TASK 3--------");

            sb.Remove(0, 14);
            Console.WriteLine(sb.ToString());

        }
    }
}
