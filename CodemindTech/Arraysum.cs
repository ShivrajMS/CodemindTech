using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class Arraysum
    {

        static void Main()
        {
            int[] arr=new int[5];
            Console.WriteLine("$Enter numbers: ");

            for (int i = 0; i < arr.Length; i++)
            {
                
                arr[i]=int.Parse(Console.ReadLine());
            }
            int sum = 0;
            for(int i=0; i < arr.Length; i++)
            {
                sum = sum + arr[i];
            }

            Console.WriteLine("the sum of the array elements  are " +sum);


            double avg = (double)sum / 5;
            Console.WriteLine("Average of array elements " +avg);

           
        }

        

       
    }
}
