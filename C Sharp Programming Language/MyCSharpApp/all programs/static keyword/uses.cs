using System;

class Uses
{

    //static variable
    class Student
    {
        public string Name;
        public static int Count = 0;  // shared by all objects

        public Student(string name)
        {
            Name = name;
            Count++;   // increases every time a new student is created
        }
    }

    //static method
    class Calculator
    {
        public static int Add(int a, int b)
        {
            return a + b;
        }
    }

    //static class
    static class Helper
    {
        public static void sayhellow()
        {
            Console.WriteLine("hello sir!");
        }
    }

    //static cosntructor
    class Config
    {
        public static string AppName;
        static Config()
        {
            AppName = "MyCSharpApp";
            Console.WriteLine("static constructor called");
        }
    }


    public static void main()
    {
        Student s1 = new Student("Nehal");
        Student s2 = new Student("Karim");

        Console.WriteLine("Total students: " + Student.Count); // Output: 2

        Console.WriteLine("a+b= " + Calculator.Add(5, 6));

        Helper.sayhellow();

        Console.WriteLine(Config.AppName);
    }
}
