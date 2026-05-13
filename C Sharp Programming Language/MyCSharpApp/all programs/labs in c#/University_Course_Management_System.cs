using System;
class University_Course_Management_System{

    class Subject{
        public int subjectId;
        public string title="";
    }

    class Course: Subject{
        int hours;

        public Course(int subjectId,string title,int hours){
            this.subjectId=subjectId;
            this.title=title;
            this.hours=hours;
        }
        public void display(){
            Console.WriteLine($"{subjectId}\tCourse \t{hours}\t{title}\n");
        }
    }
    class Seminar: Subject{
        float duration;

        public Seminar(int subjectId,string title,float duration){
            this.subjectId=subjectId;
            this.title=title;
            this.duration=duration;
        }

        public void display(){
            Console.WriteLine($"{subjectId}\tSeminar\t{duration}\t{title}\n");
        }
    }
    class Lab: Subject{
        int EquipCount;

        public Lab(int subjectId,string title,int EquipCount){
            this.subjectId=subjectId;
            this.title=title;
            this.EquipCount=EquipCount;
        }

        public void display(){
            Console.WriteLine($"{subjectId}\tLab    \t{EquipCount}\t{title}\n");
        }
    }


    public static int courseCount=0;
    public static int seminarCount=0;
    public static int labCount=0;
    static List<Course> courses = new List<Course>();
    static List<Seminar> seminars = new List<Seminar>();
    static List<Lab> labs= new List<Lab>();

    static void addCourse(){
        courseCount++;
        Console.WriteLine("add a course.\n Enter the title:");
        string title = Console.ReadLine();
        Console.WriteLine("Course hours: ");
        int hours= int.Parse(Console.ReadLine());

        Course c= new Course(courseCount,title,hours);

        courses.Add(c);
    }

    static void addSeminar(){
        seminarCount++;
        Console.WriteLine("add a seminar \nEnter title:");
        string title = Console.ReadLine();
        Console.WriteLine("Duration :");
        float hours= float.Parse(Console.ReadLine());

        Seminar s= new Seminar(seminarCount,title,hours);
        seminars.Add(s);
    }

    static void addLab(){
        labCount++;
         Console.WriteLine("add a lab \nEnter title:");
        string title = Console.ReadLine();
        Console.WriteLine("Duration :");
        int hours= int.Parse(Console.ReadLine());

        Lab l=new Lab(labCount,title,hours);
        labs.Add(l);

    }

    static void Display(){
        Console.WriteLine("Listing all subjects:\n\n\n");

        Console.WriteLine("____Course List___\n");
        Console.WriteLine("ID\tType\tCredits\t Title\n");
        foreach(Course c in courses){
            c.display();
        }
        Console.WriteLine("\n");

        Console.WriteLine("____Seminar List___\n");
        Console.WriteLine("ID\tType\tDuration   Title\n");
        foreach(Seminar s in seminars){
            s.display();
        }
        Console.WriteLine("\n");

        Console.WriteLine("____Lab List___\n");
        Console.WriteLine("ID\tType\tCredits\t Title\n");
        foreach(Lab l in labs){
            l.display();
        }
        
        Console.WriteLine("\n\n\n");
        Console.WriteLine($"Total courses: {courseCount}\n");
        Console.WriteLine($"Total seminar: {seminarCount}\n");
        Console.WriteLine($"Total lab: {labCount}\n");

    }


public static void main()
{
    int selectedNumber = 0;

    do
    {
        Console.WriteLine("University Course Management System Menu:");
        Console.WriteLine("1. Add a Course");
        Console.WriteLine("2. Add a Seminar");
        Console.WriteLine("3. Add a Lab");
        Console.WriteLine("4. List Subjects");
        Console.WriteLine("5. Exit");
        Console.Write("Select an option: ");

        string input = Console.ReadLine();

        if (int.TryParse(input, out selectedNumber))
        {
            switch (selectedNumber)
            {
                case 1:
                    addCourse();
                    Console.WriteLine("Course added.");
                    break;
                case 2:
                addSeminar();
                    Console.WriteLine("Seminar added.");
                    break;
                case 3:
                addLab();
                    Console.WriteLine("Lab added.");
                    break;
                case 4:
                    Display();
                    break;
                case 5:
                    Console.WriteLine("Exiting...");
                    break;
                default:
                    Console.WriteLine("Allowed integers 1-5. Please enter in this range.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid input. Please enter a number between 1 and 5.");
        }

        Console.WriteLine(); 

    } while (selectedNumber != 5);
}
}