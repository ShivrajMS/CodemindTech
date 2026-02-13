using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace CodemindTech
{
    internal class BasicArrayAssg
    {
        static void Main()
        {
            int[] array = new int[5];
            Console.WriteLine("Enter array elements");
            for(int i=0; i<array.Length; i++)
            {
                array[i]=int.Parse(Console.ReadLine());
            }

            Console.WriteLine("Alternate Elements");

            for (int i = 0; i < array.Length; i = i + 2)
            {
                Console.WriteLine(array[i]);
            }

            Console.WriteLine("Total Number of elements in array" +array.Length);

            

            int smallest = array[0];

            for(int i=1; i<array.Length; i++)
            {
                if (array[i]< smallest)
                {
                    smallest = array[i];
                }
            }
            Console.WriteLine("Smallest Number in array" +smallest);


            int largest = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] > largest)
                {
                    largest = array[i];
                }
            }
            Console.WriteLine("Largets element in array" +largest);


        }
    }
}
