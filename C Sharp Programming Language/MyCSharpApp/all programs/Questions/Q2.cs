using System;
using System.Collections.Generic;

namespace CodingAcademy
{
    class Person
    {
        public string Name;
        public DateTime DateOfBirth;
        public string Address;
        public string NidCardNumber;
        public string Email;
        public static int PersonCount;

        public Person(string name, DateTime dateTime, string address, string nidCardNumber,string Email)
        {
            Name = name;
            DateOfBirth = dateTime;
            Address = address;
            NidCardNumber = nidCardNumber;
            Email = Email;

            PersonCount++;
        }

    }

    class Courses
    {
        public string CourseTitle;
        public string CourseDuration;
        public double Fee;
        public static int CourseCount;
        public Courses()
        {
            CourseCount++;
        }
    }

    class Students : Person
    {
        public DateTime AdmissionDate;
        public int CompletedCourse;

        public Students(string name, DateTime dateTime, string address, string nidCardNumber, string Email, DateTime addmissionDate, int completedCourse) : base(name, dateTime, address, nidCardNumber, Email)
        {
            AdmissionDate = addmissionDate;
            CompletedCourse = completedCourse;
         }
    }

    class Tutor : Person
    {
        public string[] CourseTeach;
        public double Salary;

        public Tutor(string name, DateTime dateTime, string address, string nidCardNumber, string Email, string[] courseTeach, double salary) : base(name, dateTime, address, nidCardNumber, Email)
        {
            CourseTeach = courseTeach;
            Salary = salary;
        }
    }

    class AdminStaff : Person
    {
        public double Salary;

        public AdminStaff(string name, DateTime dateTime, string address, string nidCardNumber,string Email,double salary) : base(name,dateTime,address,nidCardNumber,Email)
        {
            Salary = salary;
        }
    }

    class codingAcademy
    {
        public static void academy()
        {
            //students
            List<Person> studentsList = new List<Person>
            {
                new Students("a",new DateTime(2000,5,20),"xyz","xyz","xyz",new DateTime(2020,5,10),4),
                new Students("a",new DateTime(2000,5,20),"xyz","xyz","xyz",new DateTime(2020,5,10),4),
                new Students("a",new DateTime(2000,5,20),"xyz","xyz","xyz",new DateTime(2020,5,10),4),
            };

            //tutors
        }
    }
}