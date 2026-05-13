using System;

class Point
{
    public int x;
    public int y;

    public Point(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public static Point operator +(Point a, Point b)
    {
        return new Point(a.x + b.x, a.y + b.y);
    }

    public static Point operator -(Point a, Point b)
    {
        return new Point(a.x - b.x, a.y - b.y);
    }

    public static Point operator *(Point a, Point b)
    {
        return new Point(a.x * b.x, a.y * b.y);
    }

    public static Point operator /(Point a, Point b)
    {
        return new Point(a.x / b.x, a.y / b.y);
    }

    // public static bool operator ==(Point a, Point b)
    // {
    //     return (a.x == b.x && a.y == b.y) ? true : false;
    // }

     public static bool operator !=(Point a, Point b)
    {
        return (a.x == b.x && a.y == b.y) ? true : false;
    }

    public static bool operator == (Point a, Point b){
            double d = (a.x-100)*(a.x-100)+(a.y-100)*(a.y-100);
            double r1 = Math.Sqrt(d);
            double e = (b.x-100)*(b.x-100)+(b.y-100)*(b.y-100);
            double r2 = Math.Sqrt(e);

            if (r1==r2)
            {
                return true;
            }
            else
                return false;
        }

    public void displayPoint()
    {
        Console.WriteLine("(x,y)=(" + x + "," + y + ")");
    }
}

class testoperator
{
    public static void main()
    {
        Point a = new Point(1, 1);
        Point b = new Point(2, 2);

        bool c = a == b;
        Console.WriteLine("a==b? " + c);
        //c.displayPoint();
    }
}