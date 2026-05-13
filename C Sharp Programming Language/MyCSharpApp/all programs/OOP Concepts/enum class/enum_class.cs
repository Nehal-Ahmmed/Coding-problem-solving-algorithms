using System;
class Enum_class
{
    //enum classes
    public enum Days
    {
        saturday,
        sunday,
        monday,
        tuesday,
        wednesday,
        thursday,
        friday
    }
    public enum Gender
    {
        Male,
        Female,
        Other
    }

    public static void main()
    {
        Gender gender = Gender.Male;

        if (gender == Gender.Male)
        {
            Console.WriteLine("Person is Female");
        }

        Days days = Days.saturday;
        if (days == Days.saturday)
        {
            Console.WriteLine("Weekend");
        }
    }
}