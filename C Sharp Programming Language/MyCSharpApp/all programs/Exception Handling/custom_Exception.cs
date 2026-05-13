using System;

class custom_Exception
{
    class MyException : Exception
    {
        public MyException(string message) : base(message) { }
        public MyException() : base("Invalid. Can not divide by odd") { }

        public MyException(int a) : base($"Invalid. Can not divide by {a} which is an odd number"){}
    }

    public static void main()
    {
        int a = 79, b = 3;
        try
        {
            if (b % 2 != 0) throw new MyException(b);
            int c = a / b;
        }
        catch (MyException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}