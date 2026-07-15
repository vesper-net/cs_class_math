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

                switch (choice)
                {
                    case 1:
                        {
                            Console.Write("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Addition operation result: " + Mathh.Add(a, b) + "\n");
                            break;
                        }

                    case 2:

                        {
                            Console.Write("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Subtraction operation result: " + Mathh.Subtract(a, b) + "\n");
                            break;
                        }

                    case 3:
                        {
                            Console.Write("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Multiplication operation result: " + Mathh.Multiply(a, b) + "\n");
                            break;
                        }

                    case 4:
                        {
                            Console.Write("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Division operation result: " + Mathh.Divide(a, b) + "\n");
                            break;
                        }

                    case 5:
                        {
                            Console.Write("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.Write("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Power operation result: " + Mathh.Power(a, b) + "\n");
                            break;
                        }

                    case 6:
                        {
                            Console.WriteLine("Enter root number: ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Square root operation result: " + Mathh.Sqr(a) + "\n");
                            break;
                        }

                    case 7:
                        {
                            Console.WriteLine("Enter your number: ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Absolute number is " + Mathh.Abs(a) + "\n");
                            break;
                        }

                    case 8:
                        {
                            Console.WriteLine("Enter your number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Factorial operation result: " + Mathh.Fac(a) + "\n");
                            break;
                        }

                    case 9:
                        {
                            Console.WriteLine("Enter first number: ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Enter second number: ");
                            double b = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Module division operation result: " + Mathh.Mod(a, b) + "\n");
                            break;
                        }

                    case 10:
                        {
                            Console.WriteLine("Enter your number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Is prime? " + Mathh.IsPrime(a) + "\n");
                            break;
                        }

                    case 11:
                        {
                            Console.WriteLine("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Greatest common division operation result: " + Mathh.Gcd(a, b) + "\n");
                            break;
                        }

                    case 12:
                        {
                            Console.WriteLine("Enter first number: ");
                            int a = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Enter second number: ");
                            int b = Convert.ToInt32(Console.ReadLine());
                            Console.WriteLine("Least common multiple operation result: " + Mathh.Lcm(a, b) + "\n");
                            break;
                        }

                    case 13:
                        {
                            Console.WriteLine("Enter your number: ");
                            double a = Convert.ToDouble(Console.ReadLine());
                            Console.WriteLine("Round operation result: " + Mathh.Round(a) + "\n");
                            break;
                        }

                    case 0:
                        {
                            Console.WriteLine("Exiting the program...");
                            return;
                        }

                    default:
                        {
                            Console.WriteLine("unknown command");
                            break;
                        }

                }
            }
            while (true);
        }
    }
}