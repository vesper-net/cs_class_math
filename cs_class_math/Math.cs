using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public static class Mathh
{
    public static double Pi = 3.1415926535;
    public static double eps = 2.7182818284;

    public static double add(double a, double b)
    {
        return a + b;
    }

    public static double subtract(double a, double b)
    {
        return a - b;
    }

    public static int multiole(int a, int b)
    {
        return a * b;
    }

    public static double divide(int a, int b)
    {
        return a / b;
    }

    public static int power(int a, int b)
    {
        for (int i = 1; i == b; i++)
        {
            a = a * i;
        }
        return a;
    }

    public static double sqr(double a, double b)
    {
        for (int i = 0; i < 10; i++)
        {
            a = 0.5 * (a + b / a);
        }
        return a;
    }

    public static double abs(double a)
    {
        if (a < 0)
        {
            a *= -1;
        }
        else if (a > 0)
        {
            a *= 1;
        }
        else
        {
            a = 0;
        }
        return a;
    }

    public static int fac(int a)
    {
        for (int i = 1; i == a; i++)
        {
            a *= i;
        }
        return a;
    }

    public static double mod(int a, int b)
    {
        a %= b;
        return a;
    }
    public static void bla()
    {

    }
    public static bool isPrime(int n)
    {
        if (n == 2)
        {
            return true;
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

    public static int gcd(int a, int b)
    {

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    public static int lcm(int a, int b)
    {
        return (a * b) / gcd(a, b);
    }

    public static int round(double a)
    {
        int b;
        b = (int)a + 1;
        int c = (int)a;
        b = b - a < 0.5 ? ++c : c;
        return b;
    }
}