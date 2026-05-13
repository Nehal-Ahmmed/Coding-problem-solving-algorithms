using System;

//used functions:
// string.IsNullOrWhiteSpace(value)

class Dot_functions
{
    class Person
    {
        private string _name;

        //property
        public string Name
        {
            get
            {
                if (string.IsNullOrEmpty(_name)) throw new Exception("First name cannot be empty");
                return _name;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("First Name can not be empty");
                }
                _name = value;
            }
        }
    }

    public static void dot_functions()
    {
        Person person1 = new Person();
        person1.Name = "Nehal";
        Console.WriteLine(person1.Name);
    }
}