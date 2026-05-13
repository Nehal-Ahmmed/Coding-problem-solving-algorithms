using System;

class lab07
{

    class CUET
    {
        public int ID;
        public string Name;
        public string Department;

        public CUET(int ID, string Name, string Department)
        {
            this.ID = ID;
            this.Name = Name;
            this.Department = Department;
        }

        public virtual void Display()
        {
         Console.Write("ID: "+ID+"\t"+"Department: "+Department+"\t  "+"name: "+Name+"  ");
     }
    }

    class CSE : CUET
    {
        public int Batch;
        public string Section;
        public string Group;

        public CSE(int ID, string Name, string Department, int Batch, string Section, string Group) : base(ID, Name, Department)  //here, id name and department will go to base class
        {
            this.Section = Section;
            this.Group = Group;
            this.Batch = Batch;
        }

        public override void Display()
        {
            base.Display();
            Console.WriteLine($"\tBatch: {Batch}\tSection: {Section}\tGroup: {Group}");
        }
    }

    class EEE : CUET
    {
        public int Batch;
        public string Section;
        public string Group;

        public EEE(int ID, string Name, string Department, int Batch, string Section, string Group) : base(ID, Name, Department)  //here, id name and department will go to base class
        {
            this.Section = Section;
            this.Group = Group;
            this.Batch = Batch;
        }

        public override void Display()
        {
            base.Display();
             Console.WriteLine($"\tBatch: {Batch}\tSection: {Section}\tGroup: {Group}");
        }
    }

    class ME : CUET
    {
        public int Batch;
        public string Section;
        public string Group;

        public ME(int ID, string Name, string Department, int Batch, string Section, string Group) : base(ID, Name, Department)  //here, id name and department will go to base class
        {
            this.Section = Section;
            this.Group = Group;
            this.Batch = Batch;
        }

        public override void Display()
        {
            base.Display();
             Console.WriteLine($"\tBatch: {Batch}\tSection: {Section}\tGroup: {Group}");
        }
    }


        public static void main()
        {
            List<CUET> students = new List<CUET>();

            students.Add(new CSE(2304097, "nehal", "cse", 4, "B1", "1"));
            students.Add(new CSE(2304098, "mehedi", "cse", 4, "B1", "2"));
            students.Add(new EEE(2302097, "habib", "eee", 2, "B1", "2"));
            students.Add(new EEE(2304095, "saiful", "eee", 2, "B1", "3"));
            students.Add(new ME(2303096, "abir", "me", 3, "B1", "1"));
            students.Add(new ME(2303091, "rana", "me", 3, "B1", "2"));

        foreach (CUET c in students)
        {
            c.Display();
        //         Console.Write("ID: "+c.ID+"\t"+"Department: "+c.Department+"\t  "+"name: "+c.Name+"  ");
            // //    if (c is CSE cs)
            // // {
            // //     Console.Write($"\tBatch: {cs.Batch}\tSection: {cs.Section}\tGroup: {cs.Group}");
            // // }
            // // else if (c is EEE ee)
            // // {
            // //     Console.Write($"\tBatch: {ee.Batch}\tSection: {ee.Section}\tGroup: {ee.Group}");
            // // }
            // // else if (c is ME me)
            // // {
            // //     Console.Write($"\tBatch: {me.Batch}\tSection: {me.Section}\tGroup: {me.Group}");
            // // }
            // //     Console.WriteLine(); 

        }
        }
    }