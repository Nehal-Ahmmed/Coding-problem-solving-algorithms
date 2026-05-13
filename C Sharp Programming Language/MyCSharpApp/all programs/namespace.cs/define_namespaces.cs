using System;

namespace define_namespaces.Calculator
{
    static class NonLinear_Calc
    {
        public static void aPLUSbSquare(int a, int b)
        {
            Console.WriteLine("(a+b)^2 = " + Math.Pow((a+b),2));
        }

        public static void aPLUSbCube(int a, int b)
        {
            Console.WriteLine("(a+b)^3 = " + Math.Pow((a+b),3));
        }
    }
    
    static class Linear_Calc
    {
        public static void Add(int a, int b)
        {
            Console.WriteLine("addition: " + (a + b));
        }

        public static void Subt(int a, int b)
        {
            Console.WriteLine("subtraction: " + (a - b));
        }
    }
    
}