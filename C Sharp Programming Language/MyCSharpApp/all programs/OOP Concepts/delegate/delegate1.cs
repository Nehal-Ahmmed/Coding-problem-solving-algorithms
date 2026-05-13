using System;

class Delegate
{

    delegate void Calculator(int a, int b);
    delegate void Calculator2(int a, int b, int c);

    public static void Add(int x, int y){
        Console.WriteLine($"{x} + {y} = {x+y}");
    }

    public static void Mul(int x, int y){
        Console.WriteLine($"{x} * {y} = {x*y}");
    }

    public static void delegate1(){
        Calculator calc= new Calculator(Add);

        calc(5,6);
        calc=Mul;
        calc(5,6);

        //multicast delegate: calc+= and calc-=
        calc+=Add;
        calc(5,6);
        calc-=Add;
        calc(5,6);

        //anonymus delegates:
        Calculator2 calc2= delegate(int x, int y, int z){
            Console.WriteLine($"{x} * {y} * {z} = {x*y*z}");
        };

        calc2(1,2,3);

        //lambda expression : in case of delegate 
        //remember : Lambda is nothign but an anonymous function
        Calculator2 calc3=(x,y,z) => Console.WriteLine($"{x} + {y} + {z} = {x+y+z}");
        calc3(1,2,3);

        calc3=(x,y,z) => Console.WriteLine($"{x} * {y} + {z} = {x*y+z}");
        calc3(1,2,3);

        calc=(x,y) => Console.WriteLine($"{x} - {y} = {x-y}");
        calc(5,6);
    }
}