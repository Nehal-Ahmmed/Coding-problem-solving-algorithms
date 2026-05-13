using System;

class sortingCollection
{
    public static void main()
    {
        List<int> numbers = new List<int> { 1, 6, 2, 8, 9 };
        numbers.Sort((a, b) => a.CompareTo(b));

        numbers.ForEach(a => Console.Write(a + " "));
    }

    class Person
    {
        public string Name;
        public int Age;

        public override string ToString()
        {
            return $"name is {Name} & Age is : {Age}";
        }
    }

    public static void main2()
    {

        List<Person> people = new List<Person>
        {
            new Person { Name = "nehal", Age = 22 },
            new Person { Name = "Prantik", Age = 18 },
             new Person { Name = "Rohan", Age = 2 }
        };

        // foreach (Person p in people)
        // {
        //     Console.WriteLine(p);
        // }

        people.Sort((a, b) => a.Age.CompareTo(b.Age));
        people.ForEach (p => Console.WriteLine(p)) ;
         
    }
}