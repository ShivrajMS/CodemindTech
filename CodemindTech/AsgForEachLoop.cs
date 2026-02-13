using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class AsgForEachLoop
    {
        static void Main()
        {
            string[] brands = { "Samsung", "Apple", "Redmi", "Vivo", "Realme", "OPPO", "LAVA",
                                "Intel", "Nokia", "Infinix", "Motorola", "nothing", "GPhone" };

            foreach (String brand in brands)
            {
                Console.WriteLine(brand);
            }
            int[] nums = {  16, 17, 18, 19, 20, 21, 22, 23, 24, 25 };

            foreach(int n in nums)
            {
                Console.WriteLine(n); 
            }
        }

    }
}
