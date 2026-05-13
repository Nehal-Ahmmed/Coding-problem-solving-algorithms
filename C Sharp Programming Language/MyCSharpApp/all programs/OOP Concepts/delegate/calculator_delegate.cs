using System;

class calculator_delegate
{

    delegate void Calculator(int x, int y);

    class Listner
    {
        public void Add(int x, int y)
        {
            Console.WriteLine("addingtion is: " + (x + y));
        }
        public void Mul(int x, int y)
        {
            Console.WriteLine("Mul is: " + x * y);
        }
    }
    public static void main()
    {
        Listner listner = new Listner();
        Calculator calculator = new Calculator(listner.Add);

        calculator(2, 6);

        calculator += listner.Mul;
        calculator(2, 6);
    }

    public static void main2()
    {
        Listner listner = new Listner();

        Calculator calculator = delegate (int a, int b)
        {
            Console.WriteLine(a + b);
        };
        calculator(2, 6);
    }
}