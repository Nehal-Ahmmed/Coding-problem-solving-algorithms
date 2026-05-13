using System;
class Default_lambda
{
    public static void main()
    {
        Func<int, int, int> func = (a, b) => a + b;

        Console.WriteLine("a+b = "+func(8, 6));
    }
}