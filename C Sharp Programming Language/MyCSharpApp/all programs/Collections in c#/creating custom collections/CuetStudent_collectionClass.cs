using System;
using System.Collections;
using System.Collections.Generic;


class CUETStudents_collectionClass
{
// Student class (assuming this structure based on usage)
public class Student
{
    public string Name { get; set; }
    public int Level { get; set; }
    public int Term { get; set; }

    public Student(string name, int level, int term)
    {
        Name = name;
        Level = level;
        Term = term;
    }
}

// Custom collection class that implements IEnumerable<T>
public class CUETStudents<T> : IEnumerable<T>
{
    private List<T> _students;
    
    public CUETStudents()
    {
        _students = new List<T>();
    }
    
    // Indexer to allow access like CSL[i] = s
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _students.Count)
                throw new IndexOutOfRangeException("Index is out of range");
            return _students[index];
        }
        set
        {
            if (index < 0 || index >= _students.Count)
                throw new IndexOutOfRangeException("Index is out of range");
            _students[index] = value;
        }
    }
    
    // Method to add items (though not used in the given code, might be useful)
    public void Add(T item)
    {
        _students.Add(item);
    }
    
    // IEnumerable<T> implementation
    public IEnumerator<T> GetEnumerator()
    {
        return _students.GetEnumerator();
    }
    
    // IEnumerable implementation (explicit)
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    // Additional methods that might be needed based on the usage:
    
    // To support the for loop with index assignment, we need to ensure capacity
    public void EnsureCapacity(int capacity)
    {
        while (_students.Count < capacity)
        {
            _students.Add(default(T));
        }
    }
}

// Main program usage
   public static void main()
    {
        CUETStudents<Student> CSL = new CUETStudents<Student>();
        
        // First ensure we have enough capacity for 5 elements
        CSL.EnsureCapacity(5);
        
        for (int i = 0; i < 5; i++)
        {
            Console.Write("Enter name: ");
            string name = Console.ReadLine();
            
            Console.Write("Enter level: ");
            int level = int.Parse(Console.ReadLine());
            
            Console.Write("Enter term: ");
            int term = int.Parse(Console.ReadLine());
            
            Student s = new Student(name: name, level: level, term: term);
            CSL[i] = s;
        }
        
        foreach (Student s in CSL)
        {
            Console.WriteLine(s.Name);
            Console.WriteLine(s.Level);
            Console.WriteLine(s.Term);
        }
    }
}