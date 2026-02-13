using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class Asg1SwitchStmt
    {

        static void Main()
        {

            int menu;

            Console.WriteLine("enter the menu number \n1.burger \n2.pizza\n3.salad\n4.paneer creespy\n0.exit ");
            menu=int.Parse(Console.ReadLine());

            switch(menu)
            {
                case 1:
                    Console.WriteLine("1.burger @rs220 ordered");
                    break;
                    case 2:
                    Console.WriteLine("2.pizza @rs150 ordered");
                    break;
                    case 3:
                    Console.WriteLine("3.salad@rs80 ordered");
                    break;
                    case 4:
                    Console.WriteLine("4. paneer creespy@200 oredered");
                    break;
                    case 0:
                    Console.WriteLine("0.Exit");
                    break;
                default:
                    Console.WriteLine("invalid choice");
                    break;

            
            }
        }
    }
}
