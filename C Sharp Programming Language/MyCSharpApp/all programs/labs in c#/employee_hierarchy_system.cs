using System;
class employee_hierarchy_system
{
    class Employee
    {
        public int ID;
        public string Name;
        public string Type;

        public Employee(int ID, string Name, string Type)
        {
            this.ID = ID;
            this.Name = Name;
            this.Type = Type;
        }

        public virtual void DisplayInfo()
        {
            Console.Write($"[{Type}] ID: {ID}, Name={Name} , Bonus={CalculateBonus()} ");
        }
        public virtual int CalculateBonus()
        {
            int bonus = 1000;
            return bonus;
        }
    }
    class Manager : Employee
    {
        public int TeamSize;

        public Manager(int ID, string Name, int TeamSize) : base(ID,Name,"Manager")
        {
            this.TeamSize = TeamSize;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"TeamMembers={TeamSize}");
        }
        public override int CalculateBonus()
        {
            return base.CalculateBonus()+200*TeamSize;
        }
    }
    class Developer : Employee
    {
        public string ProgrammingLanguage;

        public Developer(int ID, string Name,string ProgrammingLanguage) : base(ID,Name,"Developer")
        {
            this.ProgrammingLanguage = ProgrammingLanguage;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"programming language={ProgrammingLanguage}");
        }
        public override int CalculateBonus()
        {
            if (ProgrammingLanguage.ToUpper() == "C#")
            {
                return base.CalculateBonus() + 500;
            }
            else
            {
                return base.CalculateBonus() + 300;
            }
        }
    }

    public static void main()
    {
        List<Employee> list = new List<Employee>();
        Employee e1 = new Developer(1, "Nehal", "kotlin");
        list.Add(e1);
        Employee e2 = new Manager(2, "Mehedi", 5);
        list.Add(e2);
        Employee e3 = new Developer(3, "Sk", "python");
        list.Add(e3);
        Employee e4 = new Manager(4, "Asik", 3);
        list.Add(e4);
        Employee e5 = new Developer(5, "Rana", "c#");
        list.Add(e5);
        Employee e6 = new Manager(6, "Abir", 2);
        list.Add(e6);

        foreach (Employee employee in list)
        {
            employee.DisplayInfo();
        }
        
        
        
    }

}