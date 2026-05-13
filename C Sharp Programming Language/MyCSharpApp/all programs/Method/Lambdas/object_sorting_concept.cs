using System;
using System.Collections.Generic;

class Object_sorting_concept{
    class Person {
        public string Name{get; set;}
        public int Age;

        public override string ToString(){
            return $"Name : {Name} , Age : {Age} ";
        }
    }

    public static void object_sorting_concept(){
         List<Person> members = new List<Person> {
        new Person {Name= "Nehal Ahmmed", Age = 22},
        new Person {Name= "Mehedi Hasan", Age = 23},
        new Person {Name= "Saiful Islam", Age = 26},
        new Person {Name= "Habibur Rehman", Age = 25}
        };

         members.Sort((a,b)=> b.Age.CompareTo(a.Age));
         members.ForEach(mem => Console.WriteLine(mem));


    }
}