using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    

        enum year
        {
            january,
            february,
            March,
            april,
            may,
            june,
            july,
            august,
            september,
            octomber,
            november,
            december

        }

    internal class EnumAssignment
    {

        static void Main()
        {
            Console.WriteLine("Enter the month of the year ");
            String input=Console.ReadLine ();

            year month=(year)Enum.Parse(typeof(year), input);

            if(month == year.january)
            {
                Console.WriteLine("its starting month of the year");
            }
            else if(month==year.december)
            {
                Console.WriteLine("its the last month of the year");
            }
            else
            {
                Console.WriteLine("middle month");
            }

        }
    }
}

