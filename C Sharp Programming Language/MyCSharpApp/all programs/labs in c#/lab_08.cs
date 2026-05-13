// using System;
// //working with 2D cordinate system 

// class lab08
// {

//     class Point
//     {
//         public int x;
//         public int y;

//         public Point(int x, int y)
//         {
//             this.x = x;
//             this.y = y;
//         }

//         public static Point operator +(Point a, Point b)
//         {
//             return new Point(a.x + b.x, a.y + b.y);
//         }

//         public static Point operator -(Point a, Point b)
//         {
//             return new Point(a.x - b.x, a.y - b.y);
//         }

//         public static Point operator *(Point a, Point b)
//         {
//             return new Point(a.x * b.x, a.y * b.y);
//         }

//         public static Point operator /(Point a, Point b)
//         {
//             return new Point(a.x / b.x, a.y / b.y);
//         }

//         public static bool operator <(Point a, Point b)
//         {
//             if (a.x > b.x && a.y > b.y)
//             {
//                 Console.WriteLine("Point a > Point b");
//             }
//             else
//             {
//                 Console.WriteLine("Point a < Point b");
//             }
//             return true;
//         }

//         public static bool operator >(Point a, Point b)
//         {
//             if (a.x > b.x && a.y > b.y)
//             {
//                 Console.WriteLine("Point a > Point b");
//             }
//             else
//             {
//                 Console.WriteLine("Point a < Point b");
//             }
//             return true;
//         }

//         public static bool operator ==(Point a, Point b)
//         {
//             double d = (a.x - 100) * (a.x - 100) + (a.y - 100) * (a.y - 100);
//             double r1 = Math.Sqrt(d);
//             double e = (b.x - 100) * (b.x - 100) + (b.y - 100) * (b.y - 100);
//             double r2 = Math.Sqrt(e);

//             if (r1 == r2)
//             {
//                 return true;
//             }
//             else
//                 return false;
//         }

//         public static bool operator !=(Point a, Point b)
//         {
//             if (a.x == b.x && a.y == b.y)
//             {
//                 return true;
//             }
//             else
//                 return false;
//         }

//         public static Point operator ++(Point a)
//         {
//             // return new Point(a.x++, a.y++);
//             a.x++;
//             a.y++;
//             return a;
//         }

//         public static Point operator --(Point a)
//         {
//             return new Point(a.x--, a.y--);
//         }



//         public void show()
//         {
//             Console.WriteLine("x= " + this.x);
//             Console.WriteLine("y= " + this.y);

//         }
//     }

//     public static void main()
//     {
//         Point a = new Point(0, 0);
//         Point b = new Point(20, 20);
//         bool c = a == b;
//         // c.show();
//         Console.WriteLine("a == b ? =" + c);
//         // Point c = a++;
//         // Console.WriteLine("After unary operation ++ =");
//         // c.show();
//         // Point d = b--;
//         // Console.WriteLine("After unary operation -- =");
//         // d.show();
//     }
// }