using System;

class Homework5_1
{
    static int Gcd(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    static int Gcd(int a, int b, int c)
    {
        return Gcd(Gcd(a, b), c);
    }

    static void Main()
    {
        Console.WriteLine("НОД(48, 18) = " + Gcd(48, 18));
        Console.WriteLine("НОД(48, 18, 12) = " + Gcd(48, 18, 12));
    }
}
