using System;

class Explicit_interface
{
    interface IPrinter
    {
        void Print();
    }

    interface IPrinterPro
    {
        void Print(string str);
    }

    interface IScanner
    {
        void Scan();
    }

    class MultifunctionDevice : IPrinter,IPrinterPro,IScanner
    {

        void IPrinter.Print()
        {
            Console.WriteLine("Printed");
        }

        void IPrinterPro.Print(string str)
        {
            Console.WriteLine($"pro print: {str}");
        }
        public void Scan()
        {
            Console.WriteLine("Scanned document");
        }
    }
    public static void explicit_interface()
    {
        MultifunctionDevice multifunctionDevice = new MultifunctionDevice();
        IPrinter iprinter = multifunctionDevice;
        iprinter.Print();
        IPrinterPro printerPro = multifunctionDevice;
        printerPro.Print("Nehal");
    }
}