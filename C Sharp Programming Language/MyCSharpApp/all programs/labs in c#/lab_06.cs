using System;

class Animal
{
    public virtual void speak()
    {
        Console.WriteLine("animal speaks");
    }
}

class Dog : Animal
{
    public override void speak()
    {
        Console.WriteLine("dog barks");
    }
}

class Tiger : Animal {
     public override void speak()
    {
        Console.WriteLine("tiger speaks");
    }
}

class lab06
{
    public static void main()
    {


        // List<Animal> animals = new List<Animal>();
        // for (int i = 1; i < 11; i++)
        // {
        //     if (i < 6)
        //         animals.Add(new Dog());
        //     else
        //         animals.Add(new Tiger());
        // }

        //Console.WriteLine(animals);

        // for (int i = 0; i < 10; i++)
        // {
        //     animals[i].speak();
        // }

        List<Dog> dog = new List<Dog>();
        List<Tiger> tiger = new List<Tiger>();

        for (int i = 1; i < 11; i++)
        {
            dog.Add(new Dog());
            tiger.Add(new Tiger());
        }

        foreach (Dog i in dog)
        {
            i.speak();
        }
        foreach (Tiger j in tiger)
        {
            j.speak();
        }
        
        
    }
}