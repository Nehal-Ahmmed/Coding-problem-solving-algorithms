## what are linq operations in c#
    LINQ (Language Integrated Query) in C# is a powerful feature that allows you to query data from various sources using a SQL-like syntax directly in C# code. Here are the main LINQ operations:

## operations:

1. Basic Query Operations
Filtering

    // Where - filters elements based on condition
    var adults = people.Where(p => p.Age >= 18);
    Projection

    // Select - transforms elements
    var names = people.Select(p => p.Name);
    Sorting

    // OrderBy / OrderByDescending
    var sorted = people.OrderBy(p => p.Age);
    var reverseSorted = people.OrderByDescending(p => p.Age);

    // ThenBy for secondary sorting
    var multiSorted = people.OrderBy(p => p.Age).ThenBy(p => p.Name);


2. Aggregation Operations

    // Count
    int count = people.Count(p => p.Age > 30);

    // Sum
    int totalAge = people.Sum(p => p.Age);

    // Average
    double avgAge = people.Average(p => p.Age);

    // Min/Max
    int minAge = people.Min(p => p.Age);
    int maxAge = people.Max(p => p.Age);

    // Aggregate
    string allNames = people.Aggregate("", (current, p) => current + p.Name + ", ");


3. Element Operations

    // First/FirstOrDefault
    var first = people.First();
    var firstOrDefault = people.FirstOrDefault(p => p.Age > 100);

    // Last/LastOrDefault
    var last = people.Last();

    // Single/SingleOrDefault (expects exactly one element)
    var single = people.Single(p => p.Id == 1);

    // ElementAt
    var third = people.ElementAt(2);


4. Set Operations

    // Distinct - removes duplicates
    var uniqueAges = people.Select(p => p.Age).Distinct();

    // Union - combines two sequences (removes duplicates)
    var combined = list1.Union(list2);

    // Intersect - common elements
    var common = list1.Intersect(list2);

    // Except - elements in first but not in second
    var difference = list1.Except(list2);

5. Partitioning Operations

    // Skip - skips first n elements
    var skipFirst5 = people.Skip(5);

    // Take - takes first n elements
    var takeFirst5 = people.Take(5);

    // SkipWhile/TakeWhile - conditional skipping/taking
    var skipWhileYoung = people.SkipWhile(p => p.Age < 18);
6. Joining Operations

    // Join - SQL-like inner join
    var joined = from p in people
                join d in departments on p.DeptId equals d.Id
                select new { p.Name, d.DeptName };

    // GroupJoin - left outer join equivalent
    var groupJoin = from d in departments
                    join p in people on d.Id equals p.DeptId into deptPeople
                    select new { Department = d, Employees = deptPeople };

7. Grouping Operations

    // GroupBy
    var byAgeGroup = people.GroupBy(p => p.Age / 10 * 10); // Group by decade

    foreach (var group in byAgeGroup)
    {
        Console.WriteLine($"Age group: {group.Key}");
        foreach (var person in group)
        {
            Console.WriteLine($"  {person.Name}");
        }
    }

8. Conversion Operations

    // ToList/ToArray
    List<Person> list = people.ToList();
    Person[] array = people.ToArray();

    // ToDictionary
    var dict = people.ToDictionary(p => p.Id);

    // ToLookup (similar to dictionary but allows multiple values per key)
    var lookup = people.ToLookup(p => p.Age);

9. Quantification Operations

    // Any - checks if any element satisfies condition
    bool hasAdults = people.Any(p => p.Age >= 18);

    // All - checks if all elements satisfy condition
    bool allAdults = people.All(p => p.Age >= 18);

    // Contains
    bool hasJohn = people.Any(p => p.Name == "John");
    
10. LINQ Query Syntax vs Method Syntax
Query Syntax (SQL-like)

var results = from p in people
              where p.Age > 18
              orderby p.Name
              select p.Name;
Method Syntax (Fluent)

var results = people
    .Where(p => p.Age > 18)
    .OrderBy(p => p.Name)
    .Select(p => p.Name);
11. Deferred vs Immediate Execution

// Deferred execution (query is executed when iterated)
var query = people.Where(p => p.Age > 18); // No execution yet

foreach (var person in query) // Execution happens here
{
    Console.WriteLine(person.Name);
}

// Immediate execution (query executes immediately)
List<Person> list = people.Where(p => p.Age > 18).ToList(); // Executes now
12. LINQ Providers
LINQ works with different data sources:

LINQ to Objects (in-memory collections)

LINQ to SQL (databases)

LINQ to Entities (Entity Framework)

LINQ to XML (XML documents)

PLINQ (parallel LINQ)

LINQ makes data querying in C# much more expressive, readable, and type-safe compared to traditional looping constructs.