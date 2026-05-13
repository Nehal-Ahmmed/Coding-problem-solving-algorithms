using System;


class ComplexNumber
{
    public int x;
    public int y;

    public ComplexNumber(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public static ComplexNumber operator +(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.x + b.x, a.y + b.y);
    }

    public static ComplexNumber operator -(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.x - b.x, a.y - b.y);
    }

    public static ComplexNumber operator *(ComplexNumber a, ComplexNumber b)
    {
        return new ComplexNumber(a.x * b.x, a.y * b.y);
    }

    public static bool operator ==(ComplexNumber a, ComplexNumber b)
    {
        return (a.x == b.x && a.y == b.y) ? true : false;
    }

    public static bool operator !=(ComplexNumber a, ComplexNumber b)
    {
        return (a.x != b.x && a.y != b.y) ? true : false;
    }

    public  void absolute(ComplexNumber p)
    {
        int a = p.x * p.x + p.y * p.y;
        double d = Math.Sqrt(a);
        Console.WriteLine("absolute value of a is: " + d);
    }

    public void display()
    {
        Console.WriteLine( x + "+" + y + "i");
    }

}

class problem
{
    public static void main()
    {
        ComplexNumber a = new ComplexNumber(2, 3);
        ComplexNumber b = new ComplexNumber(2, 3);

                Console.Write("a=");
        a.display();
         Console.Write("b=");
        a.display();


        Console.Write("a+b=");
        ComplexNumber c = a + b;
        c.display();
                Console.Write("a-b= ");
        ComplexNumber d = a - b;
        d.display();
                Console.Write("a*b= ");
        ComplexNumber e = a * b;
        e.display();
        bool f = a == b;
        Console.WriteLine("two complex are same? :" + f);
        a.absolute(a);
        
    }
}