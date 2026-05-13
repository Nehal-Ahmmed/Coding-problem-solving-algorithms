using System;
using System.Reflection;

class rethrowing_error
{

    public static void MethodB()
    {
        throw new Exception("invalid code");
    }
    public static void MethodA()
    {
        try
        {
            MethodB();
        }
        catch (Exception ex)
        {
            throw; //like football passing from one to another
        }
    }

    public static void main()
    {
        try
        {
            MethodA();
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Console.WriteLine(ex.StackTrace);
            Console.WriteLine(ex.Source);
        }
    }
}