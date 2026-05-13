using System;

class event_email2
{

    class Publisher
    {
        public event Action Handler;

        //invoking function
        public void OnClickToSent()
        {
            Handler?.Invoke();
        }
    }

//listner 1
    class EmailToHome
    {
        public void emailToHome()
        {
            Console.WriteLine("sent to home");
        }
    }

    //listner 2
    class EmailToOffice
    {
        public void emailToOffice()
        {
            Console.WriteLine("sent to office");
        }
    }

    public static void main()
    {
        //publisher
        Publisher publisher = new Publisher();

        //listner's obj
        EmailToHome emailToHome = new EmailToHome();
        EmailToOffice emailToOffice = new EmailToOffice();

        //mapping (binding)
        publisher.Handler += emailToHome.emailToHome;
        publisher.Handler += emailToOffice.emailToOffice;


        publisher.OnClickToSent();
    }
}