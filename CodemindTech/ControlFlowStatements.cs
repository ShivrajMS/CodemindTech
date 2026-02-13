using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class ControlFlowStatements
    {

        public static void Main(String[]z)
        {
            Console.WriteLine("/n Enter the integer=");
            int m=int.Parse(Console.ReadLine());

            if(m==0)
            {
                Console.WriteLine("its zer0");
            }
            else if(m>0)
            {
                Console.WriteLine("its positive");
            }
            else if(m<0)
            {
                Console.WriteLine("its negative");
            }
            
        }
    }
}
