using System;

class Delegate_Email_System
{
    delegate void SendEmail();

    public static void SendToOffice()
    {
        Console.WriteLine("Email sent to office");
    }

    public static void SendToHome()
    {
        Console.WriteLine("Email sent to Home");
    }

    public static void SendToUSA()
    {
        Console.WriteLine("Email sent to USA");
    }

    public static void SendToVarsity()
    {
        Console.WriteLine("Email sent to varsity");
    }

    public static void delegate_Email_System()
    {
        SendEmail sendEmail = new SendEmail(SendToOffice);
        sendEmail += SendToHome;
        sendEmail += SendToUSA;
        sendEmail += SendToVarsity;

        sendEmail();
    }
}