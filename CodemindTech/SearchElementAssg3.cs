using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class SearchElementAssg3
    {
        static void Main()
        {
            string[] names = { "Alice", "Bob", "Charlie", "David", "Emily" };

            String searchname = "Charlie";

            bool found= false;


            foreach(String Name in names)
            {
                if(Name==searchname)
                {
                    found = true;
                    break;
                    
                }

            }
            if(found)
            {
                Console.WriteLine("NAME FOUND******");
            }

            else
            {
                Console.WriteLine("name not found");
            }
        }
    }
}
