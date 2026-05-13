using System;
//using System.Collections.Generic;
class SortingApplicationOfLambda{
    public static void sortingApplicationOfLambda(){
        List<int> numbers = new List<int> {1,7,2,8,6,9};

    //asceding order sorting using lambda function
        numbers.Sort((a,b)=> a.CompareTo(b));
        numbers.ForEach(num => Console.Write(num+" "));

    Console.WriteLine();
    //descending order sorting
        numbers.Sort((a,b) => b.CompareTo(a));
        numbers.ForEach(nums => Console.Write(nums + " "));
    }

    
}