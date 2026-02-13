using System;

namespace CodemindTech
{
    
    internal class CustomExceptionAsg2 : Exception
    {
        public CustomExceptionAsg2(string message) : base(message)
        {
        }
    }

    class Program
    {
        static void Main()
        {
            try
            {
                Console.Write("Enter a positive integer: ");
                int num = int.Parse(Console.ReadLine());

                if (num < 0)
                {
                    throw new CustomExceptionAsg2("Negative number is not allowed.");
                }

                Console.WriteLine("You entered: " + num);
            }
            catch (CustomExceptionAsg2 ex)
            {
                Console.WriteLine("Custom Exception: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid integer.");
            }
            finally
            {
                Console.WriteLine("Program execution completed.");
            }

            Console.ReadLine();
        }
    }
}
