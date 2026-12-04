using System;

class Exercise5_1
{
    static int Max(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        return b;
    }

    static void Main()
    {
        Console.WriteLine("Максимум из 10 и 5: " + Max(10, 5));
        Console.WriteLine("Максимум из -3 и 7: " + Max(-3, 7));
        Console.WriteLine("Максимум из 4 и 4: " + Max(4, 4));
    }
}
