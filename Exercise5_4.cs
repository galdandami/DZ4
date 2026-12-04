using System;

class Exercise5_4
{
    static int Factorial(int n)
    {
        if (n <= 1)
        {
            return 1;
        }
        return n * Factorial(n - 1);
    }

    static void Main()
    {
        Console.WriteLine("5! = " + Factorial(5));
        Console.WriteLine("7! = " + Factorial(7));
    }
}
