using System;

class Calculator
{
    static void Main()
    {
        Console.WriteLine("The numerator of the first fraction : ");
        int a = int.Parse(Console.ReadLine());

        Console.WriteLine("The denominator of the first fraction: ");
        int b = int.Parse(Console.ReadLine());

        Console.WriteLine("choose the operation : + , - , * , / ");
        string operation = Console.ReadLine();

        Console.WriteLine("The numerator of the second fraction : ");
        int c = int.Parse(Console.ReadLine());

        Console.WriteLine("The denominator of the second fraction: ");
        int d = int.Parse(Console.ReadLine());

        int resultN = 0;
        int resultD = 0;

        if (operation == "+")
        {
            resultN = a * d + b * c;
            resultD = b * d;
        }
        else if (operation == "-")
        {
            resultN = a * d - b * c;
            resultD = b * d;
        }
        else if (operation == "*")
        {
            resultN = a * c;
            resultD = b * d;
        }
        else if (operation == "/")
        {
            resultN = a * d;
            resultD = b * c;
        }

        int greatCommonDivider = GCD(resultN, resultD);
        resultN /= greatCommonDivider;
        resultD /= greatCommonDivider;

        Console.WriteLine($"result : {resultN} / {resultD}");
    }

    static int GCD(int x, int s)
    {
        while (s != 0)
        {
            int t = s;
            s = x % s;
            x = t;
        }
        return Math.Abs(x);
    }
}
