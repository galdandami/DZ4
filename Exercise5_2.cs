using System;

class Exercise5_2
{
    static void Swap(ref int a, ref int b)
    {
        int temp = a;
        a = b;
        b = temp;
    }

    static void Main()
    {
        int x = 3;
        int y = 8;

        Console.WriteLine("До обмена: x = " + x + ", y = " + y);
        Swap(ref x, ref y);
        Console.WriteLine("После обмена: x = " + x + ", y = " + y);
    }
}
