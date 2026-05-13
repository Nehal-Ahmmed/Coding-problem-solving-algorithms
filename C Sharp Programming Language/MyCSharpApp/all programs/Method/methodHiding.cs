using System;

//so method hinding is only a alternate to overriding.
class MethodHinding
{
    class Animal
    {
        public void speak()
        {
            Console.WriteLine("Animal speaks");
        }
    }

    class Dog : Animal
    {
        public new void speak()
        {
            Console.WriteLine("Dog barks");
        }
    }

    public static void methodHinding()
    {

        Animal animal = new Dog();
        animal.speak(); //animal speaks

        Dog dog = new Dog();
        dog.speak(); //replaces : no use of overriding : dog barks
    }
}