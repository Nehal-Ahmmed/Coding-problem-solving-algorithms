using System;


class Default_Exception_Handling
{
    public static void main1() {
        int a = 5 - 5;
        try
        {
            int n = 10 / a;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }


    public static void main2()
    {
        int[] arr = new int[5];
        try
        {
            arr[5] = 4;
        } catch (IndexOutOfRangeException ex) {
             Console.WriteLine(ex.Message);
        }
}
    public static void main3()
    {
        string? str = null;
        try
        {
            if (string.IsNullOrWhiteSpace(str))
                throw new ArgumentException("Null string");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    //hiararchy
    public static void main4()
    {
        int[] arr = new int[5];
        try
        {
            arr[5] = 4;
        }
        catch (DivideByZeroException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (NullReferenceException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }
}