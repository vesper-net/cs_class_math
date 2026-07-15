using System.Numerics;
using System.Runtime.CompilerServices;

namespace cs_class_math
{

    internal class Program
    {
        
            public static void Main(string[] args)
            {
            do 
            {
                Console.WriteLine("\tCalculator");

                Console.WriteLine("1. Addition");
                Console.WriteLine("2. Subtraction");
                Console.WriteLine("3. Multiplication");
                Console.WriteLine("4. Division");
                Console.WriteLine("5. Power");
                Console.WriteLine("6. Square root");
                Console.WriteLine("7. Absolute number");
                Console.WriteLine("8. Factorial");
                Console.WriteLine("9. Module Division");
                Console.WriteLine("10. Is Prime?");
                Console.WriteLine("11. Greatest Common Division");
                Console.WriteLine("12. Least Common Multiple");
                Console.WriteLine("13. Round");
                Console.WriteLine("0. Exit");

                int choice = Convert.ToInt32(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Addition operation result: " + Mathh.Add(a, b) + "\n");
                }

                else if (choice == 2) 
                {
                    Console.Write("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Subtraction operation result: " + Mathh.Subtract(a, b) + "\n");
                }

                else if (choice == 3)
                {
                    Console.Write("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Multiplication operation result: " + Mathh.Multiply(a, b) + "\n");
                }

                else if (choice == 4)
                {
                    Console.Write("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Division operation result: " + Mathh.Divide(a, b) + "\n");
                }

                else if (choice == 5)
                {
                    Console.Write("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Power operation result: " + Mathh.Power(a, b) + "\n");
                }

                else if (choice == 6)
                {
                    Console.WriteLine("Enter root number: ");
                    double a = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Square root operation result: " + Mathh.Sqr(a) + "\n");
                }

                else if (choice == 7)
                {
                    Console.WriteLine("Enter your number: ");
                    double a = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Absolute number is " + Mathh.Abs(a) + "\n");
                }

                else if (choice == 8)
                {
                    Console.WriteLine("Enter your number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Factorial operation result: " + Mathh.Fac(a) + "\n");
                }

                else if (choice == 9)
                {
                    Console.WriteLine("Enter first number: ");
                    double a = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Enter second number: ");
                    double b = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Module division operation result: " + Mathh.Mod(a, b) + "\n");
                }
                else if (choice == 10)
                {
                    Console.WriteLine("Enter your number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Is prime? " + Mathh.IsPrime(a) + "\n");
                }
                else if (choice == 11)
                {
                    Console.WriteLine("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Greatest common division operation result: " + Mathh.Gcd(a, b) + "\n");
                }
                else if (choice == 12)
                {
                    Console.WriteLine("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Least common multiple operation result: " + Mathh.Lcm(a, b) + "\n");
                }
                else if (choice == 13)
                {
                    Console.WriteLine("Enter your number: ");
                    double a = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine("Round operation result: " + Mathh.Round(a) + "\n");
                }

                else if (choice == 0)
                {
                    Console.WriteLine("Exiting the program...");
                    break;
                }

                else
                {
                    Console.WriteLine("unknown command");
                }
                
            }
            while (true);
            }
    }
}