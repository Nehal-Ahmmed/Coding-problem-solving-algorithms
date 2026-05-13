using System;

class Q4
{
    class Vehical
    {
        public string Company;
        public string Model;
        public double RentalRate;
        public int days;

        public virtual double CalculateCost()
        {
            return 0;
        }

        public override string ToString()
        {
            return $"model: {Model} Company= {Company} Rental Rate: {RentalRate}";
        }
    }

    class Car : Vehical
    {
        public override double CalculateCost()
        {
            if (days <= 7)
                return days * RentalRate;
            else
                return days * (RentalRate - RentalRate * 0.1);
        }
        
    }

    class Bike : Vehical {
        public override double CalculateCost()
        {
            if (days > 3)
            {
                return days * (RentalRate - RentalRate * 0.2);
            }
            else return days * RentalRate;
        }

    }

    class Truck : Vehical {
        public double LoadCapacity;
        public double tons;
        public override double CalculateCost()
        {
            if (tons > LoadCapacity)
            {
                double extra = tons - LoadCapacity;
                return days * RentalRate + 50 * extra;
            }
            return days * RentalRate;
        }
    }
    public static void q4()
    {
        List<Vehical> vehicals = new List<Vehical>
            {
                new Car{Company= "car company", Model= "car model",RentalRate=100,days=10},
                new Bike{Company ="bike company", Model="bike model",RentalRate=50,days=15},
                new Truck{Company="Truck Company", Model="Truck model",LoadCapacity=100,RentalRate=1000,days=50,tons=150}
            };
        foreach (Vehical v in vehicals)
        {
            Console.Write(v + " ");
            Console.WriteLine("Total cost: "+v.CalculateCost());
        }
    }
}