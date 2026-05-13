using System;
using System.Collections.Generic;
using System.Linq;

namespace VirtualFarmAnimalTracker
{
    // Base abstract class for all animals
    public abstract class Animal
    {
        public int ID { get; set; }
        public string Type { get; protected set; }
        
        public abstract string GetInfo();
    }

    // Cow class
    public class Cow : Animal
    {
        public float DailyMilk { get; set; }
        
        public Cow()
        {
            Type = "Cow";
        }
        
        public override string GetInfo()
        {
            return $"Milk/day: {DailyMilk}";
        }
    }

    // Chicken class
    public class Chicken : Animal
    {
        public int EggsPerDay { get; set; }
        
        public Chicken()
        {
            Type = "Chicken";
        }
        
        public override string GetInfo()
        {
            return $"Eggs/day: {EggsPerDay}";
        }
    }

    // Sheep class
    public class Sheep : Animal
    {
        public float WoolPerMonth { get; set; }
        
        public Sheep()
        {
            Type = "Sheep";
        }
        
        public override string GetInfo()
        {
            return $"Wool/month: {WoolPerMonth}";
        }
    }

    class Program
    {
        private static List<Animal> animals = new List<Animal>();
        private static int nextID = 1;

        public static void main(string[] args)
        {
            Console.WriteLine("=== Virtual Farm Animal Tracker ===");
            
            while (true)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                
                switch (choice)
                {
                    case "1":
                        AddCow();
                        break;
                    case "2":
                        AddChicken();
                        break;
                    case "3":
                        AddSheep();
                        break;
                    case "4":
                        ListAnimals();
                        break;
                    case "5":
                        SearchAnimal();
                        break;
                    case "6":
                        DeleteAnimal();
                        break;
                    case "7":
                        GetStatistics();
                        break;
                    case "8":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
                
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void DisplayMenu()
        {
            Console.WriteLine("\n=== Main Menu ===");
            Console.WriteLine("1. Add Cow");
            Console.WriteLine("2. Add Chicken");
            Console.WriteLine("3. Add Sheep");
            Console.WriteLine("4. List Animals");
            Console.WriteLine("5. Search Animal by ID");
            Console.WriteLine("6. Delete Animal by ID");
            Console.WriteLine("7. Get Statistics");
            Console.WriteLine("8. Exit");
            Console.Write("Enter your choice (1-8): ");
        }

        static void AddCow()
        {
            if (animals.Count >= 100)
            {
                Console.WriteLine("Farm is full! Cannot add more animals.");
                return;
            }

            Console.Write("Enter daily milk production: ");
            if (float.TryParse(Console.ReadLine(), out float milk) && milk >= 0)
            {
                Cow cow = new Cow
                {
                    ID = nextID++,
                    DailyMilk = milk
                };
                animals.Add(cow);
                Console.WriteLine($"Cow added successfully with ID: {cow.ID}");
            }
            else
            {
                Console.WriteLine("Invalid input for milk production.");
            }
        }

        static void AddChicken()
        {
            if (animals.Count >= 100)
            {
                Console.WriteLine("Farm is full! Cannot add more animals.");
                return;
            }

            Console.Write("Enter eggs per day: ");
            if (int.TryParse(Console.ReadLine(), out int eggs) && eggs >= 0)
            {
                Chicken chicken = new Chicken
                {
                    ID = nextID++,
                    EggsPerDay = eggs
                };
                animals.Add(chicken);
                Console.WriteLine($"Chicken added successfully with ID: {chicken.ID}");
            }
            else
            {
                Console.WriteLine("Invalid input for eggs per day.");
            }
        }

        static void AddSheep()
        {
            if (animals.Count >= 100)
            {
                Console.WriteLine("Farm is full! Cannot add more animals.");
                return;
            }

            Console.Write("Enter wool per month: ");
            if (float.TryParse(Console.ReadLine(), out float wool) && wool >= 0)
            {
                Sheep sheep = new Sheep
                {
                    ID = nextID++,
                    WoolPerMonth = wool
                };
                animals.Add(sheep);
                Console.WriteLine($"Sheep added successfully with ID: {sheep.ID}");
            }
            else
            {
                Console.WriteLine("Invalid input for wool production.");
            }
        }

        static void ListAnimals()
        {
            if (animals.Count == 0)
            {
                Console.WriteLine("No animals in the farm.");
                return;
            }

            Console.WriteLine("\n| ID    | Type      | Info");
            Console.WriteLine("|-------|-----------|-------------------");
            
            foreach (var animal in animals)
            {
                Console.WriteLine($"| {animal.ID,-5} | {animal.Type,-9} | {animal.GetInfo()}");
            }
        }

        static void SearchAnimal()
        {
            Console.Write("Enter ID to search: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Animal animal = animals.FirstOrDefault(a => a.ID == id);
                
                if (animal != null)
                {
                    Console.WriteLine("Found:");
                    Console.WriteLine($"ID: {animal.ID}");
                    Console.WriteLine($"Type: {animal.Type}");
                    Console.WriteLine($"Info: {animal.GetInfo()}");
                }
                else
                {
                    Console.WriteLine("Animal not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
        }

        static void DeleteAnimal()
        {
            Console.Write("Enter ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                Animal animal = animals.FirstOrDefault(a => a.ID == id);
                
                if (animal != null)
                {
                    animals.Remove(animal);
                    Console.WriteLine($"Animal with ID {id} deleted successfully.");
                }
                else
                {
                    Console.WriteLine("Animal not found.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID format.");
            }
        }

        static void GetStatistics()
        {
            int totalAnimals = animals.Count;
            if (totalAnimals == 0)
            {
                Console.WriteLine("No animals in the farm.");
                return;
            }

            int cows = animals.Count(a => a is Cow);
            int chickens = animals.Count(a => a is Chicken);
            int sheep = animals.Count(a => a is Sheep);

            float totalMilk = animals.OfType<Cow>().Sum(c => c.DailyMilk);
            int totalEggs = animals.OfType<Chicken>().Sum(c => c.EggsPerDay);
            float totalWool = animals.OfType<Sheep>().Sum(s => s.WoolPerMonth);

            double cowPercentage = Math.Round((cows / (double)totalAnimals) * 100, 2);
            double chickenPercentage = Math.Round((chickens / (double)totalAnimals) * 100, 2);
            double sheepPercentage = Math.Round((sheep / (double)totalAnimals) * 100, 2);

            Console.WriteLine($"Total Animals: {totalAnimals}");
            Console.WriteLine($"Cows: {cows}");
            Console.WriteLine($"Chickens: {chickens}");
            Console.WriteLine($"Sheep: {sheep}");
            Console.WriteLine();
            Console.WriteLine($"Total Milk/Day: {totalMilk} L");
            Console.WriteLine($"Total Eggs/Day: {totalEggs}");
            Console.WriteLine($"Total Wool/Month: {totalWool} kg");
            Console.WriteLine();
            Console.WriteLine($"Cows: {cowPercentage}%");
            Console.WriteLine($"Chickens: {chickenPercentage}%");
            Console.WriteLine($"Sheep: {sheepPercentage}%");
        }
    }
}