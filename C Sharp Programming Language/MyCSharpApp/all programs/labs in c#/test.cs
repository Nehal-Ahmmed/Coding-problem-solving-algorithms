using System;
using System.Security.Cryptography.X509Certificates;

class Student
{
    public string name="";
    public string surname="";
    public int age=0;
    public Student(string name,string surname, int age)
    {
        this.name = name;
        this.surname = surname;
        this.age = age;
    }
}
class Test
{
    public static void main()
    {
        List<Student> students = new List<Student>();
        
    }
}