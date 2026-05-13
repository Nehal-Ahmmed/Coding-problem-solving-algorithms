using System;

class Object_initialisation_syntax{

    class Person{
        public string Name{get; set;}
        public int age;

        public override string ToString(){
            return $"Name: {Name} and Age: {age}";
        }
    }

    public static void object_initialisation_syntax(){
        Person person1 = new Person {Name="Nehal Ahmmed", age= 22};
        Console.WriteLine(person1);
    }
}