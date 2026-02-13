using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class Asg2loops
    {
        static void Main()
        {
            int i, j, k;

            Console.WriteLine("FOR LOOP");
            for (i = 1; i <= 10; i++)
            {
                Console.WriteLine("Student count" +i);
            }

            Console.WriteLine("WHILE LOOP");
            j = 1;
            while(j<=10)
            {
                Console.WriteLine("Student count" + j);
                j++;
            }
            

            Console.WriteLine("DO-WHILE LOOP");
            k = 1;
            do
            {
                Console.WriteLine("student count" + k);
                k++;
            }
            while (k <= 10);
        }
    }
}
