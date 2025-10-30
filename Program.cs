using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var loopFlag = true;
            while (loopFlag)
            {
                try
                {
                    Console.WriteLine("Number divider");
                    Console.Write("Enter an integer: ");
                    var firstNumber = int.Parse(Console.ReadLine());

                    Console.Write("Enter another integer: ");
                    var secondNumber = int.Parse(Console.ReadLine());

                    var result = firstNumber / secondNumber;
                    Console.WriteLine($"{firstNumber} divided by {secondNumber} is {result}");
                }
                catch (FormatException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine("You know you can't do that!!");
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("An unexpected error occurred.");
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.Write("Would you like to try again (y/n)? ");
                    var userInput = Console.ReadLine();
                    if (userInput.ToLower() != "y")
                    {
                        loopFlag = false;
                    }
                }
            }
        }
    }
}
