using System;
class delegate_email
{
    delegate void Handler();

    public static void TOoffice()
    {
        Console.WriteLine("email sent to office");
    }
    public static void TOhouse()
    {
        Console.WriteLine("email sent to house");
    }
    public static void main()
    {
        Handler handler = new Handler(TOhouse);

        // handler();

        // handler = TOhouse;

        // handler();

        //multicast
        //mapping
        handler += TOoffice;
        handler();
    }
}