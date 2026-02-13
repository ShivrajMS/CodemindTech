using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class ArrayListAsg1
    {
        static void Main()
        {
            ArrayList a1=new ArrayList();

            a1.Add(1);
            a1.Add(2);
            a1.Add(3);
                
            a1.Add(4);
            a1.Add(5);
            a1.Add(6);
            a1.Add(7);
                

            a1.Add(8);
                
            a1.Add(9);
            a1.Add(10);

            Console.WriteLine("Arraylist Elements");

            foreach(var item in a1)
            {
                Console.WriteLine(item);
            }

            a1.Remove(4);

            a1.RemoveAt(0);

            Console.WriteLine("Arraylist after removing the values");

            foreach(var item in a1)
            {
                Console.WriteLine(item);
            }
               
        }
    }
}
