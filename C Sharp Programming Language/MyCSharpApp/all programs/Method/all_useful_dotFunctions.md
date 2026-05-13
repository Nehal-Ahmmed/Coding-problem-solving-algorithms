## Most Handy .Operations You’ll Use Daily : these all are property of class object

String: .ToUpper(), .ToLower(), .Trim(), .Replace(), .Contains(), .Split(), .Substring()

Collections: .Add(), .Remove(), .Count, .Contains(), .Clear(), .Sort()

LINQ: .Where(), .Select(), .First(), .Last(), .Sum(), .Max(), .Min()

DateTime: .Now, .AddDays(), .AddHours(), .ToString()

File: .ReadAllText(), .WriteAllText(), .Exists()


## Examples: 

## 1. String operations
    string txt = "hello world";

    Console.WriteLine(txt.Length);        // property → 11  field property of string class
    Console.WriteLine(txt.ToUpper());     // HELLO WORLD    method property of string class
    Console.WriteLine(txt.ToLower());     // hello world
    Console.WriteLine(txt.Trim());        // removes spaces
    Console.WriteLine(txt.Substring(0,5)); // "hello"
    Console.WriteLine(txt.Contains("world")); // true
    Console.WriteLine(txt.Replace("world","C#")); // hello C#

## 2. List & Collection operations

    using System.Collections.Generic;

    List<int> numbers = new List<int>() { 1, 2, 3 };

    numbers.Add(4);       // Add item
    numbers.Remove(2);    // Remove item
    Console.WriteLine(numbers.Count); // 3
    Console.WriteLine(numbers.Contains(3)); // true
    numbers.Clear();      // Empty the list

## 3. LINQ operation

    using System;
    using System.Linq;

    int[] nums = { 1, 2, 3, 4, 5 };

    var even = nums.Where(n => n % 2 == 0).ToList();
    Console.WriteLine(string.Join(", ", even));  // 2, 4

    Console.WriteLine(nums.Max());  // 5
    Console.WriteLine(nums.Min());  // 1
    Console.WriteLine(nums.Sum());  // 15

## 4. DateTime operations

    DateTime now = DateTime.Now;

    Console.WriteLine(now.ToString());   // current date/time
    Console.WriteLine(now.Year);         // year
    Console.WriteLine(now.Month);        // month
    Console.WriteLine(now.AddDays(5));   // add 5 days
    Console.WriteLine(now.DayOfWeek);    // day of week

## 5. File operations (via System.IO)

    using System.IO;

    string path = "test.txt";

    // Write
    File.WriteAllText(path, "Hello Nehal");

    // Read
    string data = File.ReadAllText(path);
    Console.WriteLine(data);





## static methods of several classes looks like .Operations : className.Method()

    string.IsNullOrEmpty(txt)       // true if string is null or ""
    string.IsNullOrWhiteSpace(txt)  // true if string is null, "" or only spaces
    string.Concat("a", "b")         // joins strings → "ab"
    string.Join(",", list)          // joins collection with delimiter
    string.Format("Hello {0}", name)// formats string with placeholders
    string.Compare("a","b")         // compares two strings (returns int)
    string.Copy("abc")              // creates a copy of a string


