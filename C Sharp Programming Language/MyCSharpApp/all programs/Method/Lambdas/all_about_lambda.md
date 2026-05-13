
## what is lambda?
 lambda is a anonymus function that follows a concise way to create a function.

## Rule of Thumb

    Func<T1,T2,...,TResult> → returns a value (TResult).

    Action<T1,T2,...> → returns void.

    Predicate<T> → takes one input and returns a bool.

## for ForEach , Sort : they want a Action<T>:

    using System;
    using System.Collections.Generic;

    class Program
    {
        public static void Main()
        {
            List<int> list = new List<int> { 1, 2, 3 };

            // Explicit Action<int>
            Action<int> printAction = a => Console.WriteLine(a);

            // Pass it to ForEach
            list.ForEach(printAction);

            // Or directly inline (common style)
            list.ForEach(a => Console.WriteLine(a));
        }
    }


