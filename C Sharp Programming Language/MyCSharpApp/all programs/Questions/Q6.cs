using System;

class Q6
{

    abstract class Shape
    {
        public abstract double CalculateArea();
    }

    class Rectangle : Shape
    {
        public double height;
        public double width;

        public override double CalculateArea()
        {
            double area = height * width;
            return area;
        }

         public override string ToString()
        {
            return $"Rectangle => {height} x {width} => Area : {CalculateArea()}";
        }
    }

    class Circle : Shape
    {
        public double radius;
        public override double CalculateArea()
        {
            double area = 3.1416 * radius * radius;
            return area;
        }

         public override string ToString()
        {
            return $"Circle => {radius} => Area : {CalculateArea()}";
        }
    }
    public static void q6()
    {
        Rectangle rectangle = new Rectangle { height = 10, width = 5 };
        Circle circle = new Circle { radius = 10 };

        Console.WriteLine(rectangle + "\n" + circle);
    }
}