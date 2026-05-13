using System;
using System.Linq;
class Where_method
{

    public static void main()
    {
        List<string> list = new List<string> { "a", "ab", "abc", "xyz", "pqrs" };

        var str = list.Where(s => s.Length > 2);

        foreach(string s in str)
        Console.WriteLine(s);
    }
}