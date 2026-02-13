using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class ConstantvsReadonly
    {
        static void Main()
        {
            Company c = new Company(101);

            c.display();

        }
    }
}
