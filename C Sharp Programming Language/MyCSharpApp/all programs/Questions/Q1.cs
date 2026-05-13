using System;

public enum Gender
{
    Male,
    Female,
    Other
}

public class Person
{
    //private fields ensuring encapsulation
    private string _firstName;
    private string _lastName;
    private DateTime _dateOfBirth;
    private Gender _gender;
    private string _address;
    private string _nidCardNumber;

    //using public property and checking data validation: 
    public string FirstName
    {
        get { return _firstName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("First name cannot be empty");
            }
            _firstName = value;
        }
    }

    public string LastName
    {
        get { return _lastName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Last Name can not be empty");
            value = _lastName;
        }
    }

    public DateTime DateOfBirth
    {
        get { return _dateOfBirth; }
        set
        {
            if (value > DateTime.Now) throw new ArgumentException("Date of birth cannot be in the future");
            _dateOfBirth = value;
        }
    }

    public Gender Gender
    {
        get { return _gender; }
        set
        {
            _gender = value;
        }
    }

    public string Address
    {
        get { return _address; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("address can not be empty");
            _address = value;
        }
    }

    public string NidCardNumber
    {
        get
        {
            if (!IsAdult())
            {
                throw new ArgumentException("Person is not adult");
            }
            return _nidCardNumber;
        }

        set
        {
            if (value.Length < 5)
            {
                throw new ArgumentException("NID card number must be at least 5 characters");
            }
            _nidCardNumber = value;
        }
    }

    public int Age
    {
        get
        {
            return DateTime.Today.Year - _dateOfBirth.Year;
        }
    }

    public bool IsAdult()
    {
        if (Age >= 18)
            return true;
        return false;
    }

    public bool IsComplete()
    {
        if (!string.IsNullOrWhiteSpace(_firstName) &&
        !string.IsNullOrWhiteSpace(_lastName) &&
        !string.IsNullOrWhiteSpace(_address) &&
        !string.IsNullOrWhiteSpace(_nidCardNumber) &&
        _dateOfBirth != default(DateTime)
        )
        {
            return true;
        }
        return false;
    }

}

class Q1
{
    public static void q1()
    {
        try
        {
            Person person = new Person
            {
                FirstName = "John",
                LastName = "Doe",
                DateOfBirth = new DateTime(2000, 5, 15),
                Gender = Gender.Male,
                Address = "123 Main Street",
                NidCardNumber = "NID123456"
            };

            Console.WriteLine($"Age: {person.Age}");
            Console.WriteLine($"Is Complete: {person.IsComplete()}");
            Console.WriteLine($"NID Card: {person.NidCardNumber}");
            
            // The private IsAdult() method would be accessible only within the class
            // Public access would require a public wrapper method if needed
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}