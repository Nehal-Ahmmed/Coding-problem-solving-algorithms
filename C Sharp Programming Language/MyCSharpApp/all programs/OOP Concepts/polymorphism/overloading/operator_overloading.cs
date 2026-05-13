using System;

class operator_overload
{
    class Complex
    {
        public int x;
        public int y;
        public Complex(int x, int y)
        {
            this.x = x;
            this.y = y;
        }

        public override string ToString()
        {
            return $"{x} + {y} i";
        }

        //operator should be overloaded for any specefic datatype; it must be static;
        public static Complex operator +(Complex a, Complex b)
        {
            return new Complex(a.x + b.x, a.y + b.y);
        }
    }

    public static void main()
    {
        Complex a = new Complex(1, 2);
        Complex b = new Complex(3, 5);

        Console.WriteLine($"a = {a}\nb= {b}");
        Console.WriteLine($"a+b = {a+b}");
    }
}