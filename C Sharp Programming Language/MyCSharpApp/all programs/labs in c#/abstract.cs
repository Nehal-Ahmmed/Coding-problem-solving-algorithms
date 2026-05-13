using System;

abstract class Shape
{
    public abstract double Area();

    public virtual void Display()
    {
        Console.WriteLine("this is a shape");
    }
}

class Circle : Shape
{
    public double r;
    public Circle(double rad)
    {
        r = rad;
    }

    public override double Area()
    {
        return 3.1416 * r * r;
    }
    public override void Display()
    {
        Console.WriteLine("this is a circle");
    }
}

class Rectangle : Shape
{
    public double a;
    public double b;

    public Rectangle(double x, double y)
    {
        a = x;
        b = y;
    }

    public override double Area()
    {
        return a * b;
    }

    public override void Display()
    {
        Console.WriteLine("this is  a rectangle");
    }
}

class Abstract
{
    public static void main() 
    {
        Circle c = new Circle(5);
        Console.WriteLine("triangle area :" + c.Area());
        c.Display();

        Rectangle r = new Rectangle(3, 4);
        Console.WriteLine("rectangle area :" + r.Area());
        r.Display();
    }
}