using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyFirstApp
{

    class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message)
        {
        }
    }

    internal class ExceptionHandling
    {
        public static void Main(string[] args)
        {
            // Exception Handling Example
            Console.WriteLine("Exception handling example");
            try
            {
                Console.Write("Enter first number: ");
                int a = int.Parse(Console.ReadLine());

                Console.Write("Enter second number: ");
                int b = int.Parse(Console.ReadLine());

                int result = a / b;   // may cause exception

                Console.WriteLine("Result: " + result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: Cannot divide by zero");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Invalid input format");
            }
            finally
            {
                Console.WriteLine("Program executed (finally block)");
            }

            Console.WriteLine();

            // Custom Exception Handling

            Console.WriteLine("Example for Custom Exception handling - Banking Service");

            int balance = 500;

            Console.WriteLine("Enter withdrawal amount");
            int amount = int.Parse(Console.ReadLine());

            try
            {
                if (amount > balance)
                {
                    throw new InsufficientBalanceException("You have insuffient balance");
                }

                balance -= amount;
                Console.WriteLine("amount withdrawn successfully");
            }
            catch(InsufficientBalanceException e)
            {
                Console.WriteLine(e.Message);
            }


            

        }
    }
}
