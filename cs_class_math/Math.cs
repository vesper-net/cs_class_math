using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public static class Mathh
{
    private const double Pi = 3.1415926535;
    private const double e = 2.7182818284;

    public static double Add(double a, double b)
    {
        return a + b;
    }

    public static double Subtract(double a, double b)
    {
        return a - b;
    }

    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    public static double Divide(double a, double b)
    {

        if (b == 0)
        {
            Console.WriteLine("don't divide by zero");
            return 0;    
        }
        return a / b;
    }

    public static long Power(int a, int b)
    {
        if (b == 0)
        {
            return 1;
        }

        int result_of_pow = 1;

        for (int i = 0; i < b; i++)
        {
            result_of_pow *= a;
        }
        return result_of_pow;
    }

    public static double Sqr(double a)
    {
        double result_of_sqr = a;

        for (int i = 0; i < 10; i++)
        {
            result_of_sqr = 0.5 * (result_of_sqr + a / result_of_sqr);
        }
        return result_of_sqr;
    }

    public static double Abs(double a)
    {
        if (a < 0)
        {
            a *= -1;
        }
        return a;
    }

    public static long Fac(int a) 
    {
        long result_of_fac = 1;

        for (int i = 1; i <= a; i++)
            {
            result_of_fac *= i;
            }
        return result_of_fac;
    }

    public static double Mod(double a, double b)
    {
        a %= b;
        return a;
    }

    public static bool IsPrime(int n)
    {
        if (n < 2) 
            { 
                return false; 
            }

        if (n == 2)
            {
                return true;
            }

        if (n % 2 == 0)
            {
                return false;
            }

        for (int i = 3; i * i <= n; i += 2)
        {
            if (n % i == 0)
            {
                return false;
            }
        }

        return true;
    }

    public static int Gcd(int a, int b)
    {

        while (b != 0) 
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    public static int Lcm(int a, int b)
    {
        return (a * b) / Gcd(a, b);
    }

    public static int Round(double a)
    {
        int b;
        b = (int)a + 1;
        int c = (int)a;
        
        if (b - a < 0.5)
        {
            c++;
        }

        else
        {
            c = c;
        }

        return b;
    }
}
