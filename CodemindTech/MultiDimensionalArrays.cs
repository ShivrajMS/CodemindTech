using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class MultiDimensionalArrays
    {
        static void Main()
        {
            int[,] Matrix = new int[ , ]
            {
                { 1,2,3},
                { 4,5,6},
                { 7,8,9},

            };

            Console.WriteLine(Matrix[0,0]);
            Console.WriteLine(Matrix[0, 1]);
            Console.WriteLine(Matrix[0, 2]);
            Console.WriteLine(Matrix[1, 0]);
            Console.WriteLine(Matrix[1, 1]);
            Console.WriteLine(Matrix[1, 2]);
            Console.WriteLine(Matrix[2, 0]);
            Console.WriteLine(Matrix[2, 1]);


        }
    }
}