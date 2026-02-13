using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class MaxMinArrayAsg2
    {
        static void Main()
        {
            int[] arr = { 60, 70, 80, 50, 90, 100};

            int max=arr[0];
            int min=arr[1]; 

            for(int i=0; i<arr.Length; i++)
            {
                if(arr[i] > max)
                    max = arr[i];

                if(arr[i] < min)
                    min = arr[i];
            }

            Console.WriteLine("maxximum value=" +max);
            Console.WriteLine("minimum value=" + min);
        }
    }
}
