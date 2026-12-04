using System;
using System.Threading;

enum Ворчливость
{
    Низкая,
    Средняя,
    Высокая
}

struct Дед
{
    public string Имя;
    public Ворчливость УровеньВорчливости;
    public string[] Фразы;
    public int Синяки;

    public static int ПосчитатьФингалы(Дед дед, params string[] мат)
    {
        int фингалы = 0;

        for (int i = 0; i < мат.Length; i++)
        {
            for (int j = 0; j < дед.Фразы.Length; j++)
            {
                if (дед.Фразы[j].Contains(мат[i]))
                {
                    фингалы++;
                    break;
                }
            }
        }

        return фингалы;
    }
}

class Program
{
    static void Main()
    {
        Task1();
        Task2();
        Task4();
        Task3();
    }

    static void Task1()
    {
        Random random = new Random();
        int[] numbers = new int[20];

        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = random.Next(1, 100);
        }

        Console.WriteLine("Исходный массив:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i] + " ");
        }
        Console.WriteLine();

        Console.Write("Введите первое число из массива: ");
        int first = int.Parse(Console.ReadLine());

        Console.Write("Введите второе число из массива: ");
        int second = int.Parse(Console.ReadLine());

        int firstIndex = Array.IndexOf(numbers, first);
        int secondIndex = Array.IndexOf(numbers, second);

        int temp = numbers[firstIndex];
        numbers[firstIndex] = numbers[secondIndex];
        numbers[secondIndex] = temp;

        Console.WriteLine("Массив после обмена:");
        for (int i = 0; i < numbers.Length; i++)
        {
            Console.Write(numbers[i] + " ");
        }
        Console.WriteLine();
    }

    static void Task2()
    {
        int product = 1;
        double average;
        int sum = Calculate(ref product, out average, 2, 4, 6, 8);

        Console.WriteLine("Сумма элементов: " + sum);
        Console.WriteLine("Произведение элементов: " + product);
        Console.WriteLine("Среднее арифметическое: " + average);
    }

    static int Calculate(ref int product, out double average, params int[] numbers)
    {
        int sum = 0;
        product = 1;

        for (int i = 0; i < numbers.Length; i++)
        {
            sum += numbers[i];
            product *= numbers[i];
        }

        average = (double)sum / numbers.Length;
        return sum;
    }

    static void Task3()
    {
        while (true)
        {
            Console.Write("Введите цифру от 0 до 9 (для выхода введите exit или закрыть): ");
            string input = Console.ReadLine();

            if (input == "exit" || input == "закрыть")
            {
                return;
            }

            int number = int.Parse(input);

            if (number < 0 || number > 9)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Clear();
                Console.WriteLine("Ошибка: число должно быть от 0 до 9");
                Thread.Sleep(3000);
                Console.ResetColor();
                Console.Clear();
            }
            else
            {
                DrawDigit(number);
            }
        }
    }

    static void DrawDigit(int digit)
    {
        switch (digit)
        {
            case 0:
                Console.WriteLine("###");
                Console.WriteLine("# #");
                Console.WriteLine("# #");
                Console.WriteLine("# #");
                Console.WriteLine("###");
                break;
            case 1:
                Console.WriteLine(" #");
                Console.WriteLine("##");
                Console.WriteLine(" #");
                Console.WriteLine(" #");
                Console.WriteLine("###");
                break;
            case 2:
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("###");
                Console.WriteLine("#  ");
                Console.WriteLine("###");
                break;
            case 3:
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("###");
                break;
            case 4:
                Console.WriteLine("# #");
                Console.WriteLine("# #");
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("  #");
                break;
            case 5:
                Console.WriteLine("###");
                Console.WriteLine("#  ");
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("###");
                break;
            case 6:
                Console.WriteLine("###");
                Console.WriteLine("#  ");
                Console.WriteLine("###");
                Console.WriteLine("# #");
                Console.WriteLine("###");
                break;
            case 7:
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("  #");
                Console.WriteLine("  #");
                Console.WriteLine("  #");
                break;
            case 8:
                Console.WriteLine("###");
                Console.WriteLine("# #");
                Console.WriteLine("###");
                Console.WriteLine("# #");
                Console.WriteLine("###");
                break;
            case 9:
                Console.WriteLine("###");
                Console.WriteLine("# #");
                Console.WriteLine("###");
                Console.WriteLine("  #");
                Console.WriteLine("###");
                break;
        }
    }

    static void Task4()
    {
        Дед[] деды = new Дед[5];

        деды[0].Имя = "Иван";
        деды[0].УровеньВорчливости = Ворчливость.Низкая;
        деды[0].Фразы = new string[] { "Молодежь пошла не та" };

        деды[1].Имя = "Петр";
        деды[1].УровеньВорчливости = Ворчливость.Средняя;
        деды[1].Фразы = new string[] { "Гады!", "Совсем стыд потеряли" };

        деды[2].Имя = "Семен";
        деды[2].УровеньВорчливости = Ворчливость.Высокая;
        деды[2].Фразы = new string[] { "Проститутки!", "Ох уж эти времена", "Ничего святого" };

        деды[3].Имя = "Борис";
        деды[3].УровеньВорчливости = Ворчливость.Средняя;
        деды[3].Фразы = new string[] { "Гады!", "Проститутки!", "В наше время было лучше", "Куда катится мир" };

        деды[4].Имя = "Николай";
        деды[4].УровеньВорчливости = Ворчливость.Высокая;
        деды[4].Фразы = new string[] { "Гады!", "Проститутки!", "Дураки", "Совсем стыд потеряли", "Молодежь пошла не та" };

        string[] мат = { "Гады", "Проститутки", "Дураки" };

        for (int i = 0; i < деды.Length; i++)
        {
            деды[i].Синяки = Дед.ПосчитатьФингалы(деды[i], мат);
            Console.WriteLine(деды[i].Имя + ": фингалов " + деды[i].Синяки);
        }
    }
}
