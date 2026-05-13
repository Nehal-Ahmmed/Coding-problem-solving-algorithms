using System;

class New_vs_override
{
    class BasePrinter
    {
        public virtual void Print()
        {
            Console.WriteLine("This is base class");
        }
    }
    //new keyword : it will not ensure polymorphism. Method will call will not 
    // depend on object type but the variable type.
    class PrinterHide : BasePrinter
    {
        public new void Print()
        {
            Console.WriteLine("This is printerHide class");
        }
    }
//override will ensure polymorphism: object type will decide which method will be called
    class PrinterOverride : BasePrinter
    {
        public override void Print()
        {
            Console.WriteLine("This is printerOverride class");
        }
    }

    public static void new_vs_override()
    {
        BasePrinter p1 = new BasePrinter();

        //no polymorphism
        PrinterHide p2 = new PrinterHide();
        BasePrinter p3 = new PrinterHide();

        //ensure polymorphism
        PrinterOverride p4 = new PrinterOverride();
        BasePrinter p5 = new PrinterOverride();

        p1.Print();
        p2.Print();
        p3.Print();
        p4.Print();
        p5.Print();
    }
}