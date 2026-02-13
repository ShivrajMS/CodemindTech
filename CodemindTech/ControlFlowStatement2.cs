using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class ControlFlowStatement2
    {


        public static void Main(String [] z)
        {

            Console.WriteLine(" Enter the integer=");
            int m = int.Parse(Console.ReadLine());

            if (m == 0)
            {
                Console.WriteLine("its zer0");
            }
            else if (m > 0)
            {
                Console.WriteLine("its positive");
            }
            else if (m < 0)
            {
                Console.WriteLine("its negative");
            }

            Console.WriteLine("Enter marks");
           int marks=int.Parse(Console.ReadLine());

            if(marks>=80)
            {
                Console.WriteLine("A grade");
            }
            else if(marks<80 && marks>=65)
            {
                Console.WriteLine("B grade");
            }
            else if(marks<65 && marks>=50)
            {
                Console.WriteLine("C grade");
            }
            else if(marks<50 && marks>=35)
            {
                Console.WriteLine("D grade");
            }
            else
            {
                Console.WriteLine("Fail");
            }
        }
    }
}
