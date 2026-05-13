using System;
class Abstract_classes
{
// Abstract class Fruit with abstract property Color
public abstract class Fruit
{
    public abstract string Color { get; }
}

// Interface IEatable with method Eat()
public interface IEatable
{
    void Eat();
}

// Derived class Blueberry
public class Blueberry : Fruit, IEatable
{
    private string _color;
    
    public Blueberry()
    {
        _color = "Blue";
    }
    
    // Implement abstract property from Fruit
    public override string Color
    {
        get { return _color; }
    }
    
    // Implement method from IEatable
    public void Eat()
    {
        Console.WriteLine("Eating Blueberry: Sweet and tangy!");
    }
    
    // Additional property specific to Blueberry
    public bool IsSweet
    {
        get { return true; }
    }
}

// Derived class Strawberry
public class Strawberry : Fruit, IEatable
{
    private string _color;
    
    public Strawberry()
    {
        _color = "Red";
    }
    
    // Implement abstract property from Fruit
    public override string Color
    {
        get { return _color; }
    }
    
    // Implement method from IEatable
    public void Eat()
    {
        Console.WriteLine("Eating Strawberry: Juicy and delicious!");
    }
    
    // Additional property specific to Strawberry
    public bool HasSeeds
    {
        get { return true; }
    }
}

    public static void main()
    {
        // Create instances of derived classes
        Blueberry blueberry = new Blueberry();
        Strawberry strawberry = new Strawberry();
        
        // Access properties and methods for Blueberry
        Console.WriteLine("=== BLUEBERRY ===");
        Console.WriteLine($"Color: {blueberry.Color}");
        Console.WriteLine($"Is Sweet: {blueberry.IsSweet}");
        blueberry.Eat();
        
        Console.WriteLine();
        
        // Access properties and methods for Strawberry
        Console.WriteLine("=== STRAWBERRY ===");
        Console.WriteLine($"Color: {strawberry.Color}");
        Console.WriteLine($"Has Seeds: {strawberry.HasSeeds}");
        strawberry.Eat();
        
        Console.WriteLine();
        
        // Demonstrate polymorphism
        Console.WriteLine("=== POLYMORPHISM DEMONSTRATION ===");
        
        Fruit[] fruits = new Fruit[] { blueberry, strawberry };
        
        foreach (Fruit fruit in fruits)
        {
            Console.WriteLine($"Fruit Color: {fruit.Color}");
            
            // Check if the fruit is eatable and call Eat method
            if (fruit is IEatable eatableFruit)
            {
                eatableFruit.Eat();
            }
            Console.WriteLine();
        }
    }
}