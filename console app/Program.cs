using System;
using System.Collections;

class Program
{
    static void Main(string[] args)
    {
        double num1, num2;
        char op;

        Console.WriteLine("====BASIC CALCULATOR====");

        Console.WriteLine("Enter First Number:");
        num1 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter operators(+,-,*,/)");
        op = Convert.ToChar(Console.ReadLine());

        Console.WriteLine("Enter Second Number:");
        num2 = Convert.ToDouble(Console.ReadLine());

        switch (op)
        {
            case '+':
                Console.WriteLine("Result =" + (num1 + num2));
                break;

            case '-':
                Console.WriteLine("Result =" + (num1 - num2));
                break;

            case '*':
                Console.WriteLine("Result =" + (num1 * num2));
                break;

            case '/':
                if (num2 != 0)
                    Console.WriteLine("Result =" + (num1 / num2));
                else
                    Console.WriteLine("Error!Division by zero is not allowed:");
                break;

            default:
                Console.WriteLine("Invalid operators!");
                break;
        }
        Console.WriteLine("\n press any kesy to exit....");
        Console.ReadKey();
    }

        }

        


                
        



        


    



