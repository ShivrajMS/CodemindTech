using System;
using System.Collections.Generic;
using System.Text;

namespace CodemindTech
{
    internal class ExceptionHdlAsg1
    {

        static void Main()
        {
            try
            {
                Console.Write("enter first number=");
                int a = int.Parse(Console.ReadLine());

                Console.Write("enter 2nd number=");
                int b = int.Parse(Console.ReadLine());

                Console.WriteLine("Addition== " + (a + b));
                Console.WriteLine("Subtraction ==" + (a - b));
                Console.WriteLine("Multiplication ==" + (a * b));
                Console.WriteLine("Division ==" + (a / b));



            }

            catch(DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot be devided by zero");
            }

            catch(OverflowException)
            {
                Console.WriteLine("Error: Too long/large integer");

            }

            catch(FormatException)
            {
                Console.WriteLine("please Enter valid Integer Values");
            }

            catch(ArithmeticException)
            {
                Console.WriteLine("Error: Arithmatic Exception occured");
            }

            finally
            {
                Console.WriteLine("programm execution completed");
            }
        }

    }
}
