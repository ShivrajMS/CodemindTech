using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class Arrays
    {

        public static void Main()
        {
            String[] mobile = new String[5];

            mobile[0] = "apple";
            mobile[1] = "samsung";
            mobile[2] = "nokia";
            mobile[3] = "vivo";
            mobile[4] = "intel";

            for (int i = 0; i < mobile.Length; i++)
            {
                Console.WriteLine(mobile[i]);


            }

            Console.WriteLine("---------------");
            String[] Mobiles = { "apple", "samsung", "nokia" };

            for (int j = 0; j < Mobiles.Length; j++)
            {
                Console.WriteLine(Mobiles[j]);
            }
        }
    }
}