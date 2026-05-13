using System;

class Event_Email_System
{
    class Publisher
    {
        public event Action Handler;

        public void OnSendClick()
        {
            Console.WriteLine("email sent successfully");

            Handler?.Invoke();
        }
    }

    public static void email()
    {
        Console.WriteLine("email successfullly to office");
    }
    public static void event_Email_System()
    {
        Publisher publisher = new Publisher();

        publisher.Handler += email;

        
    }
}