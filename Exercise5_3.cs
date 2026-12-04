using System;

class Exercise5_3
{
    static bool Factorial(int n, out int result)
    {
        result = 1;

        try
        {
            checked
            {
                for (int i = 2; i <= n; i++)
                {
                    result *= i;
                }
            }
            return true;
        }
        catch (OverflowException)
        {
            result = 0;
            return false;
        }
    }

    static void Main()
    {
        int result;

        if (Factorial(5, out result))
        {
            Console.WriteLine("5! = " + result);
        }
        else
        {
            Console.WriteLine("При вычислении 5! произошло переполнение");
        }

        if (Factorial(13, out result))
        {
            Console.WriteLine("13! = " + result);
        }
        else
        {
            Console.WriteLine("При вычислении 13! произошло переполнение");
        }
    }
}
